using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_SkillCancel : ServerPacket
    {
        protected ACreatureObject m_creature;
        protected ushort m_skillId;

        public SP_SkillCancel(ACreatureObject creature, int skillId)
        {
            m_creature = creature;
            m_skillId = (ushort)skillId;
        }

        public override void WritePacket()
        {
            WriteUInt(m_creature.ObjectId);
            WriteUShort(m_skillId);
        }
    }
}
