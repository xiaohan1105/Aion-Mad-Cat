using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_GatherAnimation : ServerPacket
    {
        byte m_action;
        PlayerObject m_gatherer;

        public SP_GatherAnimation(PlayerObject crafter, byte action)
        {
            m_gatherer = crafter;
            m_action = action;
        }

        public override void WritePacket()
        {
            WriteUInt(m_gatherer.ObjectId);
            WriteUInt(m_gatherer.TargetObjId);
            WriteUShort(m_gatherer.CastingSkillId);
            WriteByte(m_action);
        }
    }
}
