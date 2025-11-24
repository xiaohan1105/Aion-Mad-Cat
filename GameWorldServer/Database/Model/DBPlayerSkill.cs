using Common.Database;
using Common.Database.Attributes;
using Common.Database.Enums;
using System;

namespace GameWorldServer.Database.Model
{
    [DbTable("skills")]
    public class DBPlayerSkill : DbData
    {
        protected uint m_playerId;
        ushort m_id;
        ushort m_learnId;
        ushort m_level;
        DateTime m_cooltime;
        DateTime m_addedTime;

        [DbPrimaryKey]
        [DbForeignKey(typeof(DBPlayer), "id", ForeignKeyType.OnDeleteCascade, ForeignKeyType.OnUpdateCascade)]
        [DbColumn("player_id")]
        public uint PlayerId { get => m_playerId; set { m_playerId = value; OnPropertyChanged(); } }
        [DbPrimaryKey]
        [DbColumn("skill_id")]
        public ushort Id { get => m_id; set { m_id = value; OnPropertyChanged(); } }
        [DbColumn("learn_id")]
        public ushort LearnId { get => m_learnId; set { m_learnId = value; OnPropertyChanged(); } }
        [DbColumn("level")]
        [DbDefaultValue(1)]
        public ushort Level { get => m_level; set { m_level = value; OnPropertyChanged(); } }
        [DbColumn("cooltime")]
        [DbDefaultValue(0)]
        public DateTime Cooltime { get => m_cooltime; set { m_cooltime = value; OnPropertyChanged(); } }
        [DbColumn("added_time")]
        public DateTime AddedTime { get => m_addedTime; set { m_addedTime = value; OnPropertyChanged(); } }

        public DBPlayerSkill() : base()
        {

        }

        public DBPlayerSkill(uint playerId, int learnId, int skillId, ushort level) : base()
        {
            m_playerId = playerId;
            m_learnId = (ushort)learnId;
            m_id = (ushort)skillId;
            m_level = level;
            m_cooltime = DateTime.MinValue;
            m_addedTime = DateTime.Now;
        }
    }
}
