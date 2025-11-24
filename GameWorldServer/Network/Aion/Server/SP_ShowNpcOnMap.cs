using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.VisibleObjects;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_ShowNpcOnMap : ServerPacket
    {
        VisibleObject m_visibleObject;

        public SP_ShowNpcOnMap(VisibleObject visibleObject)
        {
            m_visibleObject = visibleObject;
        }

        public override void WritePacket()
        {
            WriteInt(m_visibleObject.ModelId);
            WriteInt(m_visibleObject.WorldPosition.WorldId);
            WriteInt(m_visibleObject.WorldPosition.WorldId);
            WritePosition(m_visibleObject.WorldPosition.Position);
        }
    }
}
