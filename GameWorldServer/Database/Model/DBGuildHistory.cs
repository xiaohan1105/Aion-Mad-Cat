using Common.Database;
using Common.Database.Attributes;
using Common.Database.Enums;
using GameWorldServer.Model.Guilds.Enums;
using System;

namespace GameWorldServer.Database.Model
{
    [DbTable("guild_histories")]
    public class DBGuildHistory : DbData
    {
        #region Variables
        protected uint m_id;
        protected uint m_guildId;
        protected GuildHistoryType m_type;
        protected string m_name;
        protected DateTime m_date;
        protected GuildHistoryTab m_tab;
        protected string m_description;
        #endregion
        #region Properties
        [DbPrimaryKey(true)]
        [DbColumn("id")]
        public uint Id { get => m_id; set { m_id = value; } }
        [DbForeignKey(typeof(DBGuild), "id", ForeignKeyType.OnDeleteCascade, ForeignKeyType.OnUpdateCascade)]
        [DbColumn("guild_id")]
        public uint GuildId { get => m_guildId; set { m_guildId = value; OnPropertyChanged(); } }
        [DbColumn("type")]
        public GuildHistoryType Type { get => m_type; set { m_type = value; OnPropertyChanged(); } }
        [DbColumn("name")]
        public string Name { get => m_name; set { m_name = value; OnPropertyChanged(); } }
        [DbColumn("date")]
        public DateTime Date { get => m_date; set { m_date = value; OnPropertyChanged(); } }
        [DbColumn("tab")]
        public GuildHistoryTab Tab { get => m_tab; set { m_tab = value; OnPropertyChanged(); } }
        [DbColumn("description")]
        [DbDefaultValue("''")]
        public string Description { get => m_description; set { m_description = value; OnPropertyChanged(); } }
        #endregion
        public DBGuildHistory() : base()
        {

        }

        public DBGuildHistory(uint guildId, GuildHistoryType type, string name, DateTime date, GuildHistoryTab tab, string description) : base()
        {
            m_guildId = guildId;
            m_type = type;
            m_name = name;
            m_date = date;
            m_tab = tab;
            m_description = description;
        }
    }
}
