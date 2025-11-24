using Common.Database;
using Common.Database.Attributes;
using Common.Database.Enums;
using Common.Models.Enums;
using GameWorldServer.Factories;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Enums;
using MathCore;
using System;

namespace GameWorldServer.Database.Model
{
    [DbTable("players")]
    public class DBPlayer : DbData
    {
        uint m_playerId;
        int m_accountId;
        string m_name;
        long m_experience = 0;
        long m_experienceOverflow = 0;
        long m_experienceRecoverable = 0;
        Race m_race = Race.None;
        PlayerClass m_class = PlayerClass.None;
        Gender m_gender = Gender.All;
        DateTime m_lastOnlineTime;
        DateTime? m_deletetionTime;
        int m_worldId;
        Vector3F m_position = new Vector3F();
        byte m_heading;
        bool m_jumped;
        string m_note;
        byte m_storageCubeLvl;
        uint? m_teamId;
        uint? m_guildId;
        short m_nameTitle = -1;
        short m_bonusTitle = -1;
        DateTime? m_familiarFunctionExpireTime;
        bool m_autoFamiliarFunction;
        int m_familiarSkillPoint;
        bool m_autoFamiliarSkillCharge;

        #region Database Columns
        [DbPrimaryKey]
        [DbIdLock(GameIdStorageType.Players)]
        [DbColumn("id")]
        public uint Id { get => m_playerId; set { m_playerId = value; OnPropertyChanged(); } }
        [DbColumn("account_id")]
        public int AccountId { get => m_accountId; set { m_accountId = value; OnPropertyChanged(); } }
        [DbColumn("name")]
        [DbType("varchar(32)")]
        public string Name { get => m_name; set { m_name = value; OnPropertyChanged(); } }
        [DbColumn("experience")]
        public long Experience { get => m_experience; set { m_experience = value; OnPropertyChanged(); } }
        [DbColumn("experience_recoverable")]
        public long ExperienceRecoverable { get => m_experienceRecoverable; set { m_experienceRecoverable = value; OnPropertyChanged(); } }
        [DbColumn("experience_overflow")]
        [DbDefaultValue(0)]
        public long ExperienceOverflow { get => m_experienceOverflow; set { m_experienceOverflow = value; OnPropertyChanged(); } }
        [DbColumn("world_id")]
        public int WorldId { get => m_worldId; set { m_worldId = value; OnPropertyChanged(); } }
        [DbColumn("x")]
        public float X { get => m_position.X; set { m_position.X = value; OnPropertyChanged(); } }
        [DbColumn("y")]
        public float Y { get => m_position.Y; set { m_position.Y = value; OnPropertyChanged(); } }
        [DbColumn("z")]
        public float Z { get => m_position.Z; set { m_position.Z = value; OnPropertyChanged(); } }
        public Vector3F Position { get => m_position; set { m_position = value; } }
        [DbColumn("heading")]
        public byte Heading { get => m_heading; set { m_heading = value; OnPropertyChanged(); } }
        [DbColumn("jumped")]
        public bool Jumped { get => m_jumped; set { m_jumped = value; OnPropertyChanged(); } }
        [DbColumn("note")]
        [DbDefaultValue(null)]
        public string Note { get => m_note; set { m_note = value; OnPropertyChanged(); } }
        [DbColumn("race")]
        public Race Race { get => m_race; set { m_race = value; OnPropertyChanged(); } }
        [DbColumn("class")]
        public PlayerClass Class { get => m_class; set { m_class = value; OnPropertyChanged(); } }
        [DbColumn("gender")]
        public Gender Gender { get => m_gender; set { m_gender = value; OnPropertyChanged(); } }
        [DbColumn("last_online_time")]
        public DateTime LastOnlineTime { get => m_lastOnlineTime; set { m_lastOnlineTime = value; OnPropertyChanged(); } }
        [DbColumn("deletetion_time")]
        [DbDefaultValue(null)]
        public DateTime? DeletetionTime { get => m_deletetionTime; set { m_deletetionTime = value; OnPropertyChanged(); } }
        [DbColumn("storage_cube_lvl")]
        [DbDefaultValue(0)]
        public byte StorageCubeLvl { get => m_storageCubeLvl; set { m_storageCubeLvl = value; OnPropertyChanged(); } }
        [DbColumn("team_id")]
        [DbDefaultValue(null)]
        public uint? TeamId { get => m_teamId; set { m_teamId = value; OnPropertyChanged(); } }
        [DbForeignKey(typeof(DBGuild), "id", ForeignKeyType.OnUpdateCascade, ForeignKeyType.OnDeleteSetNull)]
        [DbColumn("guild_id")]
        [DbDefaultValue(null)]
        public uint? GuildId { get => m_guildId; set { m_guildId = value; OnPropertyChanged(); } }
        [DbColumn("name_title")]
        [DbDefaultValue(-1)]
        public short NameTitle { get => m_nameTitle; set { m_nameTitle = value; OnPropertyChanged(); } }
        [DbColumn("bonus_title")]
        [DbDefaultValue(-1)]
        public short BonusTitle { get => m_bonusTitle; set { m_bonusTitle = value; OnPropertyChanged(); } }
        [DbColumn("familiar_function_time")]
        [DbDefaultValue(null)]
        public DateTime? FamiliarFunctionExpireTime { get => m_familiarFunctionExpireTime; set { m_familiarFunctionExpireTime = value; OnPropertyChanged(); } }
        [DbColumn("auto_familiar_function")]
        [DbDefaultValue(false)]
        public bool AutoFamiliarFunction { get => m_autoFamiliarFunction; set { m_autoFamiliarFunction = value; OnPropertyChanged(); } }
        [DbColumn("familiar_skill_point")]
        [DbDefaultValue(0)]
        public int FamiliarSkillPoint { get => m_familiarSkillPoint; set { m_familiarSkillPoint = value; OnPropertyChanged(); } }
        [DbColumn("auto_familiar_skill_charge")]
        [DbDefaultValue(false)]
        public bool AutoFamiliarSkillCharge { get => m_autoFamiliarSkillCharge; set { m_autoFamiliarSkillCharge = value; OnPropertyChanged(); } }
        #endregion
        public DBPlayer() : base()
        {
        }

        public DBPlayer(uint playerId, int accountId, string name) : base()
        {
            m_playerId = playerId;
            m_accountId = accountId;
            m_name = name;
        }
    }
}
