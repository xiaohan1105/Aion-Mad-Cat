using GameWorldServer.Database.Model;
using System;
using System.Diagnostics.CodeAnalysis;

namespace GameWorldServer.Model.Guilds
{
    public class GuildAnnouncement : IComparable<GuildAnnouncement>
    {
        #region Variables
        protected DBGuildAnnouncement m_dBGuildAnnouncement;
        #endregion
        #region Properties
        public DBGuildAnnouncement DBGuildAnnouncement => m_dBGuildAnnouncement;
        public uint GuildId => m_dBGuildAnnouncement.GuildId;
        public DateTime Date => m_dBGuildAnnouncement.Date;
        public string Text { get => m_dBGuildAnnouncement.Text; set { m_dBGuildAnnouncement.Text = value; m_dBGuildAnnouncement.Date = DateTime.Now; } }
        #endregion
        public GuildAnnouncement(DBGuildAnnouncement dBGuildAnnouncement)
        {
            m_dBGuildAnnouncement = dBGuildAnnouncement;
        }
        public GuildAnnouncement(uint guildId, string text)
        {
            m_dBGuildAnnouncement = new DBGuildAnnouncement(guildId, DateTime.Now, text);
        }

        public int CompareTo([AllowNull] GuildAnnouncement other)
        {
            return Date.CompareTo(other.Date);
        }
    }
}
