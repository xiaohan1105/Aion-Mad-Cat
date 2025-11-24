using Common.Database;
using Common.Database.Attributes;
using Common.Database.Enums;
using System;

namespace GameWorldServer.Database.Model
{
    [DbTable("animations")]
    public class DBPlayerAnimation : DbData
    {
        protected short m_id;
        protected uint m_playerId;
        protected bool m_active;
        protected DateTime? m_dispearTime;

        [DbPrimaryKey]
        [DbColumn("title_id")]
        public short Id { get => m_id; set { m_id = value; OnPropertyChanged(); } }
        [DbPrimaryKey]
        [DbForeignKey(typeof(DBPlayer), "id", ForeignKeyType.OnDeleteCascade, ForeignKeyType.OnUpdateCascade)]
        [DbColumn("player_id")]
        public uint PlayerId { get => m_playerId; set { m_playerId = value; OnPropertyChanged(); } }
        [DbColumn("active")]
        [DbDefaultValue(false)]
        public bool Active { get => m_active; set { m_active = value; OnPropertyChanged(); } }
        [DbColumn("dispear_time")]
        [DbDefaultValue(null)]
        public DateTime? DispearTime { get => m_dispearTime; set { m_dispearTime = value; OnPropertyChanged(); } }        
        public DBPlayerAnimation() : base()
        {

        }

        public DBPlayerAnimation(uint playerId, short id, DateTime? dispearTime) : base()
        {
            m_playerId = playerId;
            m_id = id;
            m_dispearTime = dispearTime;
            m_active = true;
        }
    }
}
