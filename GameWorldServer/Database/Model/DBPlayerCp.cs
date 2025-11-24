using Common.Database;
using Common.Database.Attributes;
using Common.Database.Enums;

namespace GameWorldServer.Database.Model
{
    [DbTable("creation_points")]
    public class DBPlayerCp : DbData
    {
        #region Variables
        uint m_playerId;
        int m_cpId;
        short m_point;
        #endregion
        [DbPrimaryKey]
        [DbForeignKey(typeof(DBPlayer), "id", ForeignKeyType.OnDeleteCascade, ForeignKeyType.OnUpdateCascade)]
        [DbColumn("player_id")]
        public uint PlayerId { get => m_playerId; set { m_playerId = value; OnPropertyChanged(); } }
        [DbPrimaryKey]
        [DbColumn("cp_id")]
        public int Id { get => m_cpId; set { m_cpId = value; OnPropertyChanged(); } }
        [DbColumn("point")]
        public short Point { get => m_point; set { m_point = value; OnPropertyChanged(); } }
        public DBPlayerCp() : base()
        {

        }

        public DBPlayerCp(uint playerId, int cpId, short point)
        {
            m_playerId = playerId;
            m_cpId = cpId;
            m_point = point;
        }
    }
}
