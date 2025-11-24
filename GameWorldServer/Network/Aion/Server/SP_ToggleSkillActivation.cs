using Common.Network.Packets.Aion;
using GameWorldServer.Model.Skills;
using GameWorldServer.Model.Skills.Templates;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_ToggleSkillActivation : ServerPacket
    {
        SkillTemplate m_skill;
        bool m_activate;

        public SP_ToggleSkillActivation(SkillTemplate skill, bool activate)
        {
            m_skill = skill;
            m_activate = activate;
        }

        public override void WritePacket()
        {
            WriteUShort((ushort)m_skill.Id);
            WriteInt(0);
            WriteBool(m_activate);
            WriteByte(0);
        }
    }
}
