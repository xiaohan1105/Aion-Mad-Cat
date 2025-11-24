using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.VisibleObjects;
using GameWorldServer.Model.AionObject.VisibleObjects.Enums;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_DespawnObject : ServerPacket
    {
        VisibleObject m_object;
        public SP_DespawnObject(VisibleObject visibleObject)
        {
            m_object = visibleObject;
        }

        public override void WritePacket()
        {
            WriteUInt(m_object.ObjectId);
            WriteByte(m_object.Controller.DespawnType.GetTime());
            WriteByte(m_object.Controller.DespawnType.GetMask());
        }
    }
}
