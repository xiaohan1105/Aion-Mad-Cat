using Common.Database;
using Common.Database.Attributes;
using Common.Database.Enums;
using System;


namespace GameWorldServer.Database.Model
{
    [DbTable("skin_skills")]
    public class DBPlayerSkinSkill : DbData
    {
        protected uint m_playerId;
        short m_id;
        bool m_active;
        DateTime? m_dispearTime;

        [DbPrimaryKey]
        [DbForeignKey(typeof(DBPlayer), "id", ForeignKeyType.OnDeleteCascade, ForeignKeyType.OnUpdateCascade)]
        [DbColumn("player_id")]
        public uint PlayerId { get => m_playerId; set { m_playerId = value; OnPropertyChanged(); } }
        [DbPrimaryKey]
        [DbColumn("skin_id")]
        public short Id { get => m_id; set { m_id = value; OnPropertyChanged(); } }
        [DbColumn("active")]
        public bool Active { get => m_active; set { m_active = value; OnPropertyChanged(); } }
        [DbColumn("dispear_time")]
        public DateTime? DispearTime { get => m_dispearTime; set { m_dispearTime = value; OnPropertyChanged(); } }

        public DBPlayerSkinSkill() : base()
        {

        }

        public DBPlayerSkinSkill(uint playerId, short id, bool active, DateTime? expireTime)
        {
            m_playerId = playerId;
            m_id = id;
            m_active = active;
            m_dispearTime = expireTime;
        }
    }
}
