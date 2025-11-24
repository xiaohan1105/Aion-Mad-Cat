using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures;
using MathCore;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_ForcedMove : ServerPacket
    {
        #region Variables
        protected ACreatureObject m_forcer;
        protected ACreatureObject m_forced;
        protected Vector3F m_location;
        protected byte m_moveType;
        #endregion
        public SP_ForcedMove(ACreatureObject forcer, ACreatureObject forced, Vector3F location, byte moveType)
        {
            m_forcer = forcer;
            m_forced = forced;
            m_location = location;
            m_moveType = moveType;
        }

        public override void WritePacket()
        {
            WriteUInt(m_forcer.ObjectId);
            WriteUInt(m_forced.ObjectId);
            WriteByte(m_moveType);
            WritePosition(m_location);
        }
    }
}
