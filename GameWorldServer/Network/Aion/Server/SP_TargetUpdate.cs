using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.VisibleObjects;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_TargetUpdate : ServerPacket
    {
        VisibleObject m_object;

        public SP_TargetUpdate(VisibleObject visibleObject)
        {
            m_object = visibleObject;
        }

        public override void WritePacket()
        {
            WriteUInt(m_object.ObjectId);
            WriteUInt(m_object.TargetObjId);
        }
    }
}
