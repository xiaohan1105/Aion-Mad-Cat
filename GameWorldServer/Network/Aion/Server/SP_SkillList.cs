using Common.Network.Packets.Aion;
using Common.Utilities;
using GameWorldServer.Model.Skills;
using GameWorldServer.Model.Skills.Containers;
using GameWorldServer.Model.Skills.Enums;
using System.Collections.Generic;
using System.Linq;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_SkillList : ServerPacket
    {
        IEnumerable<PlayerSkill> m_skills;
        int m_messageId = 0;
        bool m_isFirst = false;

        public static SP_SkillList CreateLogin(PlayerSkillList playerSkills) => new SP_SkillList(playerSkills.Skills) { m_isFirst = true };
        public static SP_SkillList CreateAddNewSkills(IEnumerable<PlayerSkill> skills, int messageId = 0) => new SP_SkillList(skills, messageId);
        public static SP_SkillList CreateAddNewStigmaSkills(List<PlayerStigmaSkill> skills, bool showMsg = true) => new SP_SkillList(skills, showMsg ? 1300401 : 0);
        public static SP_SkillList CreateAddNewVisionSkills(List<PlayerStigmaSkill> skills, bool showMsg = true) => new SP_SkillList(skills, showMsg ? 1402891 : 0);
        public static SP_SkillList CreateAddNewSkill(PlayerSkill playerSkill, int messageId = 0) => new SP_SkillList(new PlayerSkill[] { playerSkill }, messageId);
        public static SP_SkillList CreateUpdateSkill(PlayerSkill playerSkill, int messageId = 0) => new SP_SkillList(new PlayerSkill[] { playerSkill }, messageId);
        public static SP_SkillList CreateUpdateSkills(IEnumerable<PlayerSkill> skills, int messageId = 0) => new SP_SkillList(skills, messageId);

        protected SP_SkillList(IEnumerable<PlayerSkill> skills, int messageId = 0)
        {
            m_skills = skills;
            m_messageId = messageId;
        }

        public override void WritePacket()
        {
            WriteShort((short)m_skills.Count());
            WriteBool(m_isFirst);
            PlayerSkill playerSkill = null;
            foreach (var skill in m_skills)
            {
                playerSkill = skill;
                WriteUShort(skill.Id);
                WriteUShort(skill.Level);
                WriteByte(0);
                WriteByte(0);//Extra Level
                if(skill.PlayerSkillType == PlayerSkillType.Normal)//Extra level == 0
                {
                    WriteInt(skill.AddedTime.ToUnixSec());
                }
                else
                {
                    WriteInt(skill.Id == 30001 || skill.Id == 30002 || skill.Id == 30003 ? 1 : 0);
                }
                WriteByte((byte)skill.PlayerSkillType);
            }
            WriteInt(m_messageId);
            if (m_messageId != 0)
            {
                WriteAionDescription(playerSkill.NameId);
                WriteString(playerSkill.Level.ToString());
                WriteString(playerSkill.BonusLevel == 0 ? "" : playerSkill.BonusLevel.ToString());
            }
        }
    }
}
