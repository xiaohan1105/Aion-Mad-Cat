using Common.Database;
using Common.Database.Attributes;
using GameWorldServer.Factories;
using GameWorldServer.Model.Guilds.Enums;
using System;

namespace GameWorldServer.Database.Model
{
    [DbTable("guilds")]
    public class DBGuild : DbData
    {
        #region Variables
        protected uint m_id;
        protected string m_name;
        protected byte m_level;
        protected byte m_rank;
        protected long m_points;
        protected GuildPermission m_deputyPermission;
        protected GuildPermission m_centurionPermission;
        protected GuildPermission m_legionaryPermission;
        protected GuildPermission m_volunteerPermission;
        protected uint m_territoryId;
        protected GuildJoinType m_joinType;
        protected ushort m_minLvl;
        protected string m_description;
        protected DateTime? m_disbandDate;
        #endregion
        #region Properties
        [DbPrimaryKey]
        [DbIdLock(GameIdStorageType.Guilds)]
        [DbColumn("id")]
        public uint Id { get => m_id; set { m_id = value; } }
        [DbColumn("name")]
        public string Name { get => m_name; set { m_name = value; OnPropertyChanged(); } }
        [DbColumn("level")]
        public byte Level { get => m_level; set { m_level = value; OnPropertyChanged(); } }
        [DbColumn("rank")]
        public byte Rank { get => m_rank; set { m_rank = value; OnPropertyChanged(); } }
        [DbColumn("points")]
        public long Points { get => m_points; set { m_points = value; OnPropertyChanged(); } }
        [DbColumn("deputy_permission")]
        public GuildPermission DeputyPermission { get => m_deputyPermission; set { m_deputyPermission = value; OnPropertyChanged(); } }
        [DbColumn("centurion_permission")]
        public GuildPermission CenturionPermission { get => m_centurionPermission; set { m_centurionPermission = value; OnPropertyChanged(); } }
        [DbColumn("legionary_permission")]
        public GuildPermission LegionaryPermission { get => m_legionaryPermission; set { m_legionaryPermission = value; OnPropertyChanged(); } }
        [DbColumn("volunteer_permission")]
        public GuildPermission VolunteerPermission { get => m_volunteerPermission; set { m_volunteerPermission = value; OnPropertyChanged(); } }
        [DbColumn("territory_id")]
        public uint TerritoryId { get => m_territoryId; set { m_territoryId = value; OnPropertyChanged(); } }
        [DbColumn("join_type")]
        public GuildJoinType JoinType { get => m_joinType; set { m_joinType = value; OnPropertyChanged(); } }
        [DbColumn("min_lvl")]
        public ushort MinLvl { get => m_minLvl; set { m_minLvl = value; OnPropertyChanged(); } }
        [DbColumn("description")]
        public string Description { get => m_description; set { m_description = value; OnPropertyChanged(); } }
        [DbColumn("disband_date")]
        [DbDefaultValue(null)]
        public DateTime? DisbandDate { get => m_disbandDate; set { m_disbandDate = value; OnPropertyChanged(); } }
        #endregion
        public DBGuild() : base()
        {
        }

        public DBGuild(uint id, string name, byte level, byte rank, long points, string description) : base()
        {
            m_id = id;
            m_name = name;
            m_level = level;
            m_rank = rank;
            m_points = points;
            m_description = description;
            m_deputyPermission = GuildPermission.DeputyDefault;
            m_centurionPermission = GuildPermission.CenturionDefault;
            m_legionaryPermission = GuildPermission.LegionaryDefault;
            m_volunteerPermission = GuildPermission.VolunteerDefault;
            m_joinType = GuildJoinType.Free;
            m_minLvl = 1;
        }
    }
}
