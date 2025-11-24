using GameWorldServer.Database.Model;
using GameWorldServer.Model.Guilds.Enums;
using System;
using System.Diagnostics.CodeAnalysis;

namespace GameWorldServer.Model.Guilds
{
    public class GuildHistory : IComparable<GuildHistory>
    {
        #region Variables
        protected DBGuildHistory m_dBGuildHistory;
        #endregion
        #region Properties
        public DBGuildHistory DBGuildHistory => m_dBGuildHistory;
        public uint GuildId => m_dBGuildHistory.GuildId;
        public GuildHistoryType Type => m_dBGuildHistory.Type;
        public string Name => m_dBGuildHistory.Name;
        public DateTime Date => m_dBGuildHistory.Date;
        public GuildHistoryTab Tab => m_dBGuildHistory.Tab;
        public string Description => m_dBGuildHistory.Description;
        #endregion
        public GuildHistory(DBGuildHistory dBGuildHistory)
        {
            m_dBGuildHistory = dBGuildHistory;
        }

        public GuildHistory(uint guildId, GuildHistoryType type, string name, GuildHistoryTab tab, string description)
        {
            m_dBGuildHistory = new DBGuildHistory(guildId, type, name, DateTime.Now, tab, description);
        }

        public int CompareTo([AllowNull] GuildHistory other)
        {
            return Date.CompareTo(other.Date);
        }
    }
}
