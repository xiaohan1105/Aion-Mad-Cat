using Common.Network.Packets.Aion;
using GameWorldServer.Model.Skills;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_SkillRemove : ServerPacket
    {
        PlayerSkill m_skill;

        public SP_SkillRemove(PlayerSkill skill)
        {
            m_skill = skill;
        }

        public override void WritePacket()
        {
            WriteUShort(m_skill.Id);
            WriteByte((byte)m_skill.Level);
            WriteByte((byte)m_skill.PlayerSkillType);
        }
    }
}
