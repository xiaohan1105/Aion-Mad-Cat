using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_UpdateVisualState : ServerPacket
    {
        ACreatureObject m_creature;

        public SP_UpdateVisualState(ACreatureObject creature)
        {
            m_creature = creature;
        }

        public override void WritePacket()
        {
            WriteUInt(m_creature.ObjectId);
            WriteByte((byte)m_creature.VisualState);
            WriteByte((byte)m_creature.SeeState);
            WriteBool(m_creature.IsInVisualState(CreatureVisualState.Blinking));
        }
    }
}
