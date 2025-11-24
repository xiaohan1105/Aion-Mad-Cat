using Common.Database;
using Common.Database.Attributes;
using Common.Database.Enums;
using System;

namespace GameWorldServer.Database.Model
{
    [DbTable("guild_announcements")]
    public class DBGuildAnnouncement : DbData
    {
        #region Variables
        protected uint m_guildId;
        protected DateTime m_date;
        protected string m_text;
        #endregion
        #region Properties       
        [DbPrimaryKey]
        [DbForeignKey(typeof(DBGuild), "id", ForeignKeyType.OnDeleteCascade, ForeignKeyType.OnUpdateCascade)]
        [DbColumn("guild_id")]
        public uint GuildId { get => m_guildId; set { m_guildId = value; } }
        [DbPrimaryKey]
        [DbColumn("date")]
        public DateTime Date { get => m_date; set { m_date = value; OnPropertyChanged(); } }
        [DbColumn("text")]
        public string Text { get => m_text; set { m_text = value; OnPropertyChanged(); } }
        #endregion
        public DBGuildAnnouncement() : base()
        {

        }
        public DBGuildAnnouncement(uint guildId, DateTime date, string text) : base()
        {
            m_guildId = guildId;
            m_date = date;
            m_text = text;
        }
    }
}
