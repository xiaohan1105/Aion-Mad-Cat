using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_CreatureImmobilize : ServerPacket
    {
        ACreatureObject m_creature;

        public SP_CreatureImmobilize(ACreatureObject creature)
        {
            m_creature = creature;
        }

        public override void WritePacket()
        {
            WriteUInt(m_creature.ObjectId);
            WritePosition(m_creature.WorldPosition.Position);
            WriteByte(m_creature.WorldPosition.Heading);
        }
    }
}
