using Common.Database;
using Common.Database.Attributes;
using Common.Database.Enums;
using QuestCore.Enums;
using System;

namespace GameWorldServer.Database.Model
{
    [DbTable("quests")]
    public class DBPlayerQuest : DbData
    {
        #region Variables
        protected uint m_playerId;
        protected int m_id;
        protected QuestState m_state;
        protected int m_sections;
        protected byte m_completedCount;
        protected DateTime? m_completedDate;
        protected DateTime? m_nextRepeatDate;
        #endregion
        #region Properties
        [DbPrimaryKey]
        [DbForeignKey(typeof(DBPlayer), "id", ForeignKeyType.OnDeleteCascade, ForeignKeyType.OnUpdateCascade)]
        [DbColumn("player_id")]
        public uint PlayerId { get => m_playerId; set { m_playerId = value; OnPropertyChanged(); } }
        [DbPrimaryKey]
        [DbColumn("quest_id")]
        public int Id { get => m_id; set { m_id = value; OnPropertyChanged(); } }
        [DbColumn("status")]
        public QuestState State { get => m_state; set { m_state = value; OnPropertyChanged(); } }
        [DbColumn("sections")]
        public int Sections { get => m_sections; set { m_sections = value; OnPropertyChanged(); } }
        [DbColumn("complete_count")]
        public byte CompletedCount { get => m_completedCount; set { m_completedCount = value; OnPropertyChanged(); } }
        [DbColumn("complete_date")]
        [DbDefaultValue(null)]
        public DateTime? CompletedDate { get => m_completedDate; set { m_completedDate = value; OnPropertyChanged(); } }
        [DbColumn("next_repeat_date")]
        [DbDefaultValue(null)]
        public DateTime? NextRepeatDate { get => m_nextRepeatDate; set { m_nextRepeatDate = value; OnPropertyChanged(); } }
        #endregion
        public DBPlayerQuest() : base()
        {

        }

        public DBPlayerQuest(uint playerId, int id, QuestState state, int sections, byte completedCount, DateTime? completedDate, DateTime? nextRepeatDate) : base()
        {
            m_playerId = playerId;
            m_id = id;
            m_state = state;
            m_sections = sections;
            m_completedCount = completedCount;
            m_completedDate = completedDate;
            m_nextRepeatDate = nextRepeatDate;
        }
    }
}
