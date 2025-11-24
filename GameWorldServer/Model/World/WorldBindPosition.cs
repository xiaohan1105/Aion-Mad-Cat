using GameWorldServer.Database.Model;
using MathCore;

namespace GameWorldServer.Model.World
{
    public class WorldBindPosition
    {
        #region Variables
        protected DBBindPosition m_dBBindPosition;
        #endregion
        #region Properties
        public DBBindPosition DBBindPosition => m_dBBindPosition;
        public int WorldId { get => m_dBBindPosition.WorldId; set => m_dBBindPosition.WorldId = value; }
        public Vector3F Position { get => m_dBBindPosition.Position; set => m_dBBindPosition.Position = value; }
        public float X { get => m_dBBindPosition.X; set { m_dBBindPosition.X = value; } }
        public float Y { get => m_dBBindPosition.Y; set { m_dBBindPosition.Y = value; } }
        public float Z { get => m_dBBindPosition.Z; set { m_dBBindPosition.Z = value; } }
        public byte Heading { get => m_dBBindPosition.Heading; set => m_dBBindPosition.Heading = value; }
        #endregion
        public WorldBindPosition(DBBindPosition dBBindPosition)
        {
            m_dBBindPosition = dBBindPosition;
        }
        public WorldBindPosition(uint playerId, WorldPosition position = null)
        {
            m_dBBindPosition = new DBBindPosition(playerId, position);
        }
    }
}
