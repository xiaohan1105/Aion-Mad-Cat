using Common.Network.Packets.Aion;
using GameWorldServer.Model.Skills;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_SkillCast : ServerPacket
    {
        SkillObject m_skill;

        public SP_SkillCast(SkillObject skill)
        {
            m_skill = skill;
        }

        public override void WritePacket()
        {
            WriteUInt(m_skill.Effector.ObjectId);
            WriteUShort((ushort)m_skill.Template.Id);
            WriteByte((byte)m_skill.SkillLevel);
            WriteByte(m_skill.TargetType);
            switch (m_skill.TargetType)
            {
                case 0:
                case 3:
                case 4:
                    WriteUInt(m_skill.FirstTargetObjectId);
                    break;
                case 1:
                    WritePosition(m_skill.TargetLocation);
                    break;
                case 2:
                    WritePosition(m_skill.TargetLocation);
                    Skip(8 * 4);
                    break;
                default:
                    break;
            }
            WriteUShort(m_skill.CastingTime);
            WriteByte(0);
            WriteFloat(m_skill.Effector.CreatureStats.GetCastingSpeedWithSubType(m_skill.Template.SubType));
            WriteBool(m_skill.IsCharge);
            WriteShort(m_skill.SkinId);
        }
    }
}
