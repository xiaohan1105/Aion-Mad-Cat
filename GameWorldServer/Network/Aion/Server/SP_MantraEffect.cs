using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_MantraEffect : ServerPacket
    {
        ACreatureObject m_effecter;
        ushort m_skillId;

        public SP_MantraEffect(ACreatureObject effecter, ushort skillId)
        {
            m_effecter = effecter;
            m_skillId = skillId;
        }

        public override void WritePacket()
        {
            WriteUInt(0);
            WriteUInt(m_effecter.ObjectId);
            WriteInt(m_skillId);
        }
    }
}
