using Common.Database;
using Common.Startup;
using Common.Startup.Attributes;
using Common.Startup.Enums;
using Common.Utilities;
using Common.Utilities.Patterns;
using GameWorldServer.Data;
using GameWorldServer.Database;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using GameWorldServer.Model.Guilds.Enums;
using GameWorldServer.Model.Rankings.Abyss;
using GameWorldServer.Model.Rankings.Abyss.Enums;
using GameWorldServer.Model.World.Services;
using GameWorldServer.Network.Aion.Server;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Services
{
    [Startup(StartupType.Other)]
    public sealed class AbyssPlayerService : Singleton<AbyssPlayerService>, IStartup
    {
        private static int m_rankUpdateTime = 21600000;//6 hour

        private ConcurrentDictionary<uint, AbyssRank> m_lightAbyssRanks = new ConcurrentDictionary<uint, AbyssRank>();
        private ConcurrentDictionary<uint, AbyssRank> m_darkAbyssRanks = new ConcurrentDictionary<uint, AbyssRank>();

        private List<SP_AbyssPlayerRanks> m_lightRankingPackets = new List<SP_AbyssPlayerRanks>();
        private List<SP_AbyssPlayerRanks> m_darkRankingPackets = new List<SP_AbyssPlayerRanks>();

        private object m_packetLock = new object();

        private SP_AbyssRankLimits m_lightRankingLimitPacket = null;
        private SP_AbyssRankLimits m_darkRankingLimitPacket = null;

        public IEnumerable<SP_AbyssPlayerRanks> GetRankingPackets(Race race) => race == Race.PcLight ? m_lightRankingPackets : m_darkRankingPackets;

        public void Initialize()
        {
            var abyssRanks = GameDbCollection.Instance.AbyssRanks.GetObjects().CastObjects<AbyssRank>();
            foreach (var rank in abyssRanks)
            {
                switch (rank.Race)
                {
                    case Race.PcLight:
                        m_lightAbyssRanks.TryAdd(rank.PlayerId, rank);
                        break;
                    case Race.PcDark:
                        m_darkAbyssRanks.TryAdd(rank.PlayerId, rank);
                        break;
                }
            }
            UpdateRanking(Race.PcLight);
            UpdateRanking(Race.PcDark);
            ThreadPoolManager.Schedule(GetType().Name, () => 
            {
                UpdateRanking(Race.PcLight);
                UpdateRanking(Race.PcDark);
                GameDbCollection.Instance.AbyssRanks.SaveObjects(m_lightAbyssRanks.Values.Select(r => r.DBAbyssRank));
                GameDbCollection.Instance.AbyssRanks.SaveObjects(m_darkAbyssRanks.Values.Select(r => r.DBAbyssRank));
            }, m_rankUpdateTime, m_rankUpdateTime);
        }
        private void UpdateRanking(Race race)
        {
            List<AbyssRank> ranks;
            if (race == Race.PcLight)
                ranks = m_lightAbyssRanks.Values.ToList();
            else
                ranks = m_darkAbyssRanks.Values.ToList();

            ranks.Sort();

            AbyssRankType[] rankTypes = (AbyssRankType[])Enum.GetValues(typeof(AbyssRankType));
            Array.Sort(rankTypes, new FuncComparer<AbyssRankType>((a, b) => -a.CompareTo(b)));

            Stack<int> limits = new Stack<int>();
            int limit, pos = 1;
            foreach (var rankType in rankTypes)
            {
                if (rankType == AbyssRankType.None) continue;

                SelectRank(rankType, race, ref pos, ref ranks, out limit);
                limits.Push(limit);
            }

            UpdatePackets(race, limits);
        }
        private void SelectRank(AbyssRankType rankType, Race race, ref int pos, ref List<AbyssRank> ranks, out int limit)
        {
            limit = 0;
            var template = rankType.GetTemplate(race);

            if (template == null) return;
            
            int count = template.RequireOrder == 0 ? ranks.Count : template.RequireOrder;
            limit = rankType > AbyssRankType.SoldierRank1 ? template.RequirePointGp : template.RequirePoint;
            AbyssRank rank;
            AbyssRankType oldRank;
            for (int i = 0; i < count; i++)
            {
                if (ranks.Count == 0) return;

                rank = ranks[0];
                oldRank = rank.Rank;
                if (rank.GloryPoint >= template.RequirePointGp && template.RequirePointGp != 0)
                {
                    rank.Rank = rankType;
                    if (rank.TopRank < rank.Rank)
                        rank.TopRank = rank.Rank;

                    if (pos != -1)
                    {
                        rank.OldRankPosition = rank.RankPosition;
                        rank.RankPosition = pos++;
                    }
                    if (rank.GloryPoint < limit)
                        limit = rank.GloryPoint;

                    ranks.RemoveAt(0);//TODO Update abyss packet
                    if (oldRank != rank.Rank)
                    {
                        WorldService.Instance.GetPlayer(rank.PlayerId)?.PlayerController.OnUpdateAbyssRank();
                    }
                    continue;
                }
                if (rank.AbyssPoint >= template.RequirePoint && template.RequirePoint != 0)
                {
                    rank.Rank = rankType;
                    if (rank.TopRank < rank.Rank)
                        rank.TopRank = rank.Rank;

                    if (pos != -1)
                    {
                        rank.OldRankPosition = rank.RankPosition;
                        rank.RankPosition = pos++;
                    }

                    ranks.RemoveAt(0);//TODO Update abyss packet
                    if (oldRank != rank.Rank)
                    {
                        WorldService.Instance.GetPlayer(rank.PlayerId)?.PlayerController.OnUpdateAbyssRank();
                    }
                    continue;
                }
            }
        }
        private AbyssRankType GetAbyssPointRank(AbyssRank rank)
        {
            var templates = DataManager.Instance.AbyssRanks.GetAbyssPointTemplates(rank.Race);
            if (templates == null) return AbyssRankType.SoldierRank9;
            foreach (var template in templates)
            {
                if (rank.AbyssPoint >= template.RequirePoint && template.RequirePoint != 0)
                {
                    return rank.Rank;
                }
            }
            return AbyssRankType.SoldierRank9;
        }
        private void UpdatePackets(Race race, IEnumerable<int> limits)
        {
            List<SP_AbyssPlayerRanks> packets = race == Race.PcLight ? m_lightRankingPackets : m_darkRankingPackets;
            ConcurrentDictionary<uint, AbyssRank> ranks = race == Race.PcLight ? m_lightAbyssRanks : m_darkAbyssRanks;
            List<SP_AbyssPlayerRanks> newPackets = new List<SP_AbyssPlayerRanks>();
            var lastUpdate = DateTime.Now;
            int page = 1;
            for (int i = 0; i < ranks.Count; i += 44)
            {
                if (ranks.Count > i + 44)
                    newPackets.Add(new SP_AbyssPlayerRanks(race, ranks.Skip(i).Take(44).Select(r => r.Value), lastUpdate, page));
                else
                    newPackets.Add(new SP_AbyssPlayerRanks(race, ranks.Skip(i).Take(44).Select(r => r.Value), lastUpdate, page, true));
                page++;
            }
            lock (m_packetLock)
            {
                packets.Clear();
                packets.AddRange(newPackets);

                if (race == Race.PcLight)
                    m_lightRankingLimitPacket = new SP_AbyssRankLimits(limits);
                else
                    m_darkRankingLimitPacket = new SP_AbyssRankLimits(limits);
            }
        }
        public SP_AbyssRankLimits GetLimitPacket(Race race) => race == Race.PcLight ? m_lightRankingLimitPacket : m_darkRankingLimitPacket;
        public AbyssRank GetAbyssRank(uint playerId)
        {
            if (m_lightAbyssRanks.ContainsKey(playerId)) return m_lightAbyssRanks[playerId];
            if (m_darkAbyssRanks.ContainsKey(playerId)) return m_darkAbyssRanks[playerId];
            return null;
        }
        public void AddNewAbyssRank(AbyssRank newRank)
        {
            if (newRank.Race == Race.PcLight) m_lightAbyssRanks.TryAdd(newRank.PlayerId, newRank);
            else m_darkAbyssRanks.TryAdd(newRank.PlayerId, newRank);
        }
        public static void AddAbyssPoint(PlayerObject player, long point, bool silverStar = false)
        {
            if (player == null || point == 0) return;

            var abyss = player.AbyssRank;
            if (abyss == null) return;

            if (point > 0)
            {
                if (silverStar)
                {
                    int star = 0, bonus = 0;//TODO Silver start energy
                }
                player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_MSG_COMBAT_MY_ABYSS_POINT_GAIN(point));
            }
            else
            {
                player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_MSG_USE_ABYSSPOINT(-point));
            }

            if (SetAbyssPoint(player.ObjectId, abyss.AbyssPoint + point))
                player.PlayerController.OnUpdateAbyssRank();

            player.PlayerController.OnUpdateAbyssPoints();

            if (player.Guild != null && point > 0)
            {
                player.Guild.AddPoint(point);
                player.Guild.SendPacket(new SP_GuildEdit(GuildEditAction.ChangePoints, player.Guild));
            }
        }
        public static void AddGloryPoint(PlayerObject player, int point)
        {
            if (player == null || point == 0) return;

            var abyss = player.AbyssRank;
            if (abyss == null) return;

            if (point > 0)
            {
                player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_MSG_GLORY_POINT_GAIN(point));
            }
            else if (point < 0)
            {
                player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_MSG_GLORY_POINT_LOSE_COMMON(point));
            }
            else return;

            SetGloryPoint(player.ObjectId, abyss.GloryPoint + point);
            player.PlayerController.OnUpdateAbyssPoints();
        }
        public static bool SetAbyssPoint(uint playerId, long point)
        {
            var abyss = Instance.GetAbyssRank(playerId);
            if (abyss == null) return false;

            abyss.AbyssPoint = point;
            var newRank = Instance.GetAbyssPointRank(abyss);

            if (abyss.Rank != newRank)
            {
                abyss.Rank = newRank;
                return true;
            }
            return false;
        }
        public static void SetGloryPoint(uint playerId, int point)
        {
            var abyss = Instance.GetAbyssRank(playerId);
            if (abyss == null) return;

            abyss.GloryPoint = point;
        }
    }
}
