using Common.Database;
using Common.Startup;
using Common.Startup.Attributes;
using Common.Startup.Enums;
using Common.Utilities;
using Common.Utilities.Patterns;
using GameWorldServer.Database;
using GameWorldServer.Model.AionObject.Items.Services;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Templates;
using GameWorldServer.Model.Guilds.Enums;
using GameWorldServer.Model.Guilds.Factories;
using GameWorldServer.Network.Aion.Server;
using System.Collections.Generic;
using System.Linq;

namespace GameWorldServer.Model.Guilds.Services
{
    [Startup(StartupType.Other)]
    public class GuildService : Singleton<GuildService>, IStartup
    {
        #region Variables
        protected Dictionary<uint, Guild> m_loadedGuilds;
        protected SortedSet<Guild> m_guildsForSearch;
        #endregion
        #region Properties
        public StartupType StartupType => StartupType.World;
        #endregion
        public GuildService()
        {
            m_loadedGuilds = new Dictionary<uint, Guild>();
            m_guildsForSearch = new SortedSet<Guild>();
        }

        public void Initialize()
        {
            Log.Info($"Initialize guilds");
            LoadGuildsForSearch();
        }

        public IEnumerable<Guild> SearchGuilds(Race race, GuildJoinType joinType = GuildJoinType.None, string name = null) => m_guildsForSearch.Where((g) =>
        {
            if (g.BrigadeGeneral.Race != race)
                return false;

            if (joinType != GuildJoinType.None && joinType != g.JoinType)
                return false;

            if (name != null && !g.Name.ToLower().Contains(name.ToLower()))
                return false;

            return true;
        });
        public Guild CreateGuild(PlayerObject player, string guildName)
        {
            var newGuild = GuildFactory.CreateGuild(guildName);

            GameDbCollection.Instance.Guilds.SaveObject(newGuild.DBGuild);
            GameDbCollection.Instance.GuildEmblems.SaveObject(newGuild.Emblem.DBGuildEmblem);

            var announcement = newGuild.AddAnnouncement("");

            newGuild.AddMember(player, GuildMemberRank.BrigadeGeneral);
            newGuild.SendPacket(new SP_GuildEdit(announcement));
            //TODO legion_edit
            newGuild.AddHistory("", GuildHistoryType.Create);
            newGuild.AddHistory(player.Name, GuildHistoryType.Join);

            player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_GUILD_CREATED(newGuild.Name));

            m_guildsForSearch.Add(newGuild);

            return newGuild;
        }
        public Guild GetGuild(uint guildId)
        {
            if (m_loadedGuilds.ContainsKey(guildId))
            {
                return m_loadedGuilds[guildId];
            }
            var guild = LoadGuild(guildId);
            m_loadedGuilds.Add(guildId, guild);
            return guild;
        }
        protected void LoadGuildsForSearch()
        {
            var guildDbs = GameDbCollection.Instance.Guilds.GetObjects();
            foreach (var guildDb in guildDbs)
            {
                var dBMembers = GameDbCollection.Instance.GuildMembers.FindAll(m => m.GuildId, guildDb.Id);
                var members = new List<GuildMember>();
                PlayerTemplate template;
                foreach (var member in dBMembers)
                {
                    template = null;
                    if (member.Rank == GuildMemberRank.BrigadeGeneral)
                        template = GameDbCollection.Instance.Players.Find(p => p.Id, member.PlayerId).CastObject<PlayerTemplate>();

                    members.Add(new GuildMember(member, template));
                }
                m_guildsForSearch.Add(new Guild(guildDb, members));
            }
            Log.Info($"-> Loaded guilds:\t\t{m_guildsForSearch.Count}");
        }
        protected Guild LoadGuild(uint guildId)
        {
            var guildDb = GameDbCollection.Instance.Guilds.Find(g => g.Id, guildId);
            var emblem = GameDbCollection.Instance.GuildEmblems.Find(g => g.GuildId, guildId).CastObject<GuildEmblem>();
            var histories = GameDbCollection.Instance.GuildHistories.FindAll(g => g.GuildId, guildId).CastObjects<GuildHistory>();
            var announcements = GameDbCollection.Instance.GuildAnnouncements.FindAll(g => g.GuildId, guildId).CastObjects<GuildAnnouncement>();
            var joinRequests = GameDbCollection.Instance.GuildJoinRequests.FindAll(g => g.GuildId, guildId).CastObjects<GuildJoinRequest>();
            var dBMembers = GameDbCollection.Instance.GuildMembers.FindAll(g => g.GuildId, guildId);
            var players = GameDbCollection.Instance.Players.FindAll(p => p.GuildId, guildId).CastObjects<PlayerTemplate>().ToDictionary(p => p.Id);

            var members = new List<GuildMember>();
            foreach (var member in dBMembers)
            {
                if (players.ContainsKey(member.PlayerId))
                {
                    members.Add(new GuildMember(member, players[member.PlayerId]));
                }
            }

            var items = ItemService.GetGuildItems(guildId);

            return new Guild(guildDb, members, emblem, histories, announcements, joinRequests, items);
        }
    }
}
