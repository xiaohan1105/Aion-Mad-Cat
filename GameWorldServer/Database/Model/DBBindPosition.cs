using Common.Database;
using Common.Database.Attributes;
using Common.Database.Enums;
using GameWorldServer.Model.World;
using MathCore;

namespace GameWorldServer.Database.Model
{
    [DbTable("bind_positions")]
    public class DBBindPosition : DbData
    {
        #region Variables
        protected uint m_playerId;
        protected int m_worldId;
        protected Vector3F m_position = new Vector3F();
        protected byte m_heading;
        #endregion
        #region Properties
        [DbPrimaryKey]
        [DbForeignKey(typeof(DBPlayer), "id", ForeignKeyType.OnDeleteCascade, ForeignKeyType.OnUpdateCascade)]
        [DbColumn("player_id")]
        public uint PlayerId { get => m_playerId; set { m_playerId = value; OnPropertyChanged(); } }
        [DbColumn("world_id")]
        public int WorldId { get => m_worldId; set { m_worldId = value; OnPropertyChanged(); } }
        [DbColumn("x")]
        public float X { get => m_position.X; set { m_position.X = value; OnPropertyChanged(); } }
        [DbColumn("y")]
        public float Y { get => m_position.Y; set { m_position.Y = value; OnPropertyChanged(); } }
        [DbColumn("z")]
        public float Z { get => m_position.Z; set { m_position.Z = value; OnPropertyChanged(); } }
        [DbColumn("heading")]
        public byte Heading { get => m_heading; set { m_heading = value; OnPropertyChanged(); } }
        public Vector3F Position { get => m_position; set { m_position = value; OnPropertyChanged("X"); OnPropertyChanged("Y"); OnPropertyChanged("Z"); } }
        #endregion
        public DBBindPosition() : base()
        {
        }

        public DBBindPosition(uint playerId, WorldPosition position) : base()
        {
            m_playerId = playerId;

            if (position == null) return;

            m_worldId = position.WorldId;
            m_position = position.Position;
            m_heading = position.Heading;
        }
    }
}
