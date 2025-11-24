using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_CraftAnimation : ServerPacket
    {
        byte m_action;
        PlayerObject m_crafter;

        public SP_CraftAnimation(PlayerObject crafter, byte action)
        {
            m_crafter = crafter;
            m_action = action;
        }

        public override void WritePacket()
        {
            WriteUInt(m_crafter.ObjectId);
            WriteUInt(m_crafter.TargetObjId);
            WriteUShort(m_crafter.CastingSkillId);
            WriteByte(m_action);
        }
    }
}
