using Common.Database;
using Common.Database.Attributes;
using Common.Database.Enums;
using System;

namespace GameWorldServer.Database.Model
{
    [DbTable("titles")]
    public class DBPlayerTitle : DbData
    {
        protected short m_id;
        protected uint m_playerId;
        protected DateTime? m_dispearTime;

        [DbPrimaryKey]
        [DbColumn("title_id")]
        public short Id { get => m_id; set { m_id = value; OnPropertyChanged(); } }
        [DbPrimaryKey]
        [DbForeignKey(typeof(DBPlayer), "id", ForeignKeyType.OnDeleteCascade, ForeignKeyType.OnUpdateCascade)]
        [DbColumn("player_id")]
        public uint PlayerId { get => m_playerId; set { m_playerId = value; OnPropertyChanged(); } }
        [DbColumn("dispear_time")]
        [DbDefaultValue(null)]
        public DateTime? DispearTime { get => m_dispearTime; set { m_dispearTime = value; OnPropertyChanged(); } }
        public DBPlayerTitle() : base()
        {

        }

        public DBPlayerTitle(uint playerId, short id, DateTime? dispearTime)
        {
            m_playerId = playerId;
            m_id = id;
            m_dispearTime = dispearTime;
        }
    }
}
