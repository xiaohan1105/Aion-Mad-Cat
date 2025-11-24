using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.VisibleObjects;
using System;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_LookAtObject : ServerPacket
    {
        VisibleObject m_visibleObject;
        VisibleObject m_target;

        public SP_LookAtObject(VisibleObject visibleObject)
        {
            m_visibleObject = visibleObject;
            m_target = visibleObject.Target;
        }

        public override void WritePacket()
        {
            WriteUInt(m_visibleObject.ObjectId);
            WriteUInt(m_target != null ? m_target.ObjectId : 0);
            WriteByte(m_target != null ? (byte)MathF.Abs(128 - m_target.WorldPosition.Heading) : m_visibleObject.WorldPosition.Heading);
        }
    }
}
