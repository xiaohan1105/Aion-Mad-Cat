using Common.Database;
using Common.Database.Attributes;
using Common.Database.Enums;
using Common.Models.Enums;
using GameWorldServer.Data;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Enums;
using GameWorldServer.Model.Rankings.Abyss.Enums;

namespace GameWorldServer.Database.Model
{
    [DbTable("abyss_rank")]
    public class DBAbyssRank : DbData
    {
        uint m_playerId;
        AbyssRankType m_rank, m_topRank;
        int m_killCount, m_dailyKillCount, m_weeklyKillCount, m_lastKillCount;
        long m_abyssPoint, m_dailyAbyssPoint, m_weeklyAbyssPoint, m_lastAbyssPoint, m_exp;
        int m_gloryPoint, m_dailyGloryPoint, m_weeklyGloryPoint, m_lastGloryPoint;
        Race m_race;
        Gender m_gender;
        PlayerClass m_playerClass;
        string m_name, m_guildName;
        byte m_level;

        [DbPrimaryKey]
        [DbForeignKey(typeof(DBPlayer), "id", ForeignKeyType.OnDeleteCascade, ForeignKeyType.OnUpdateCascade)]
        [DbColumn("player_id")]
        public uint PlayerId { get => m_playerId; set { m_playerId = value; OnPropertyChanged(); } }
        [DbColumn("kill_count")]
        public int KillCount { get => m_killCount; set { m_killCount = value; OnPropertyChanged(); } }
        [DbColumn("abyss_point")]
        public long AbyssPoint { get => m_abyssPoint; set { m_abyssPoint = value; OnPropertyChanged(); } }
        [DbColumn("glory_point")]
        public int GloryPoint { get => m_gloryPoint; set { m_gloryPoint = value; OnPropertyChanged(); } }
        [DbColumn("rank")]
        public AbyssRankType Rank { get => m_rank; set { m_rank = value; OnPropertyChanged(); } }
        [DbColumn("top_rank")]
        public AbyssRankType TopRank { get => m_topRank; set { m_topRank = value; OnPropertyChanged(); } }
        [DbColumn("daily_kill_count")]
        public int DailyKillCount { get => m_dailyKillCount; set { m_dailyKillCount = value; OnPropertyChanged(); } }
        [DbColumn("daily_abyss_point")]
        public long DailyAbyssPoint { get => m_dailyAbyssPoint; set { m_dailyAbyssPoint = value; OnPropertyChanged(); } }
        [DbColumn("daily_glory_point")]
        public int DailyGloryPoint { get => m_dailyGloryPoint; set { m_dailyGloryPoint = value; OnPropertyChanged(); } }
        [DbColumn("weekly_kill_count")]
        public int WeeklyKillCount { get => m_weeklyKillCount; set { m_weeklyKillCount = value; OnPropertyChanged(); } }
        [DbColumn("weekly_abyss_point")]
        public long WeeklyAbyssPoint { get => m_weeklyAbyssPoint; set { m_weeklyAbyssPoint = value; OnPropertyChanged(); } }
        [DbColumn("weekly_glory_point")]
        public int WeeklyGloryPoint { get => m_weeklyGloryPoint; set { m_weeklyGloryPoint = value; OnPropertyChanged(); } }
        [DbColumn("last_kill_count")]
        public int LastKillCount { get => m_lastKillCount; set { m_lastKillCount = value; OnPropertyChanged(); } }
        [DbColumn("last_abyss_point")]
        public long LastAbyssPoint { get => m_lastAbyssPoint; set { m_lastAbyssPoint = value; OnPropertyChanged(); } }
        [DbColumn("last_glory_point")]
        public int LastGloryPoint { get => m_lastGloryPoint; set { m_lastGloryPoint = value; OnPropertyChanged(); } }
        [DbJoin(typeof(DBPlayer), "race")]
        public Race Race { get => m_race; set { m_race = value; } }
        [DbJoin(typeof(DBPlayer), "gender")]
        public Gender Gender { get => m_gender; set { m_gender = value; } }
        [DbJoin(typeof(DBPlayer), "class")]
        public PlayerClass Class { get => m_playerClass; set { m_playerClass = value; } }
        [DbJoin(typeof(DBPlayer), "name")]
        public string Name { get => m_name; set { m_name = value; } }
        [DbJoin(typeof(DBPlayer), typeof(DBGuild), "name", "guild_id", "id", JoinType.Left)]
        public string GuildName { get => m_guildName; set { m_guildName = value; } }
        [DbJoin(typeof(DBPlayer), "experience")]
        public long Experience { get => m_exp; set { m_exp = value; m_level = DataManager.Instance.PlayerExperienceSet.GetLevelFromExp(m_exp, m_race); } }
        public byte Level => m_level;
        public DBAbyssRank() : base()
        {

        }

        public DBAbyssRank(uint playerId) : base()
        {
            m_playerId = playerId;
            m_rank = AbyssRankType.SoldierRank9;
        }
    }
}
