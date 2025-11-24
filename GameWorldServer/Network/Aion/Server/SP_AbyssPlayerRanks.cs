using Common.Network.Packets.Aion;
using Common.Utilities;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using GameWorldServer.Model.Rankings.Abyss;
using System;
using System.Collections.Generic;
using System.Linq;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_AbyssPlayerRanks : ServerPacket
    {
        #region Variables
        Race m_race;
        IEnumerable<AbyssRank> m_ranks;
        DateTime m_lastUpdate;
        int m_page;
        bool m_endPack;
        #endregion
        public SP_AbyssPlayerRanks(Race race, IEnumerable<AbyssRank> ranks, DateTime lastUpdate, int page = 0, bool endPack = false)
        {
            m_race = race;
            m_ranks = ranks;
            m_lastUpdate = lastUpdate;
            m_page = page;
            m_endPack = endPack;
        }
        public override void WritePacket()
        {
            WriteInt((int)m_race);
            WriteInt(m_lastUpdate.ToUnixSec());
            WriteInt(m_page);
            WriteInt(m_endPack ? 0x7F : 0);//0 nothing, 1 update table ???
            WriteShort(m_ranks.Count());

            foreach (var rank in m_ranks)
            {
                WriteInt(rank.RankPosition);
                WriteInt((int)rank.Rank);
                WriteInt(rank.OldRankPosition);//TODO check recovers
                WriteUInt(rank.PlayerId);
                WriteInt((int)rank.Race);
                WriteInt((int)rank.Class);
                WriteInt((int)rank.Gender);
                WriteLong(rank.AbyssPoint);
                WriteInt(rank.GloryPoint);
                WriteShort(rank.Level);
                WriteString(rank.Name, 52);
                WriteString(rank.GuildName, 86);
            }
        }
    }
}
