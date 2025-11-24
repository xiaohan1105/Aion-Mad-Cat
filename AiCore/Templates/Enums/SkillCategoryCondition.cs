using System.Xml.Serialization;

namespace AiCore.Templates.Enums
{
    public enum SkillCategoryCondition
    {
        [XmlEnum("SKILLCTG_PHYSICAL_DEBUFF")]
        SkillctgPhysicalDebuff,
        [XmlEnum("SKILLCTG_MENTAL_DEBUFF")]
        SkillctgMentalDebuff,
        [XmlEnum("SKILLCTG_CHAIN_SKILL")]
        SkillctgChainSkill,
        [XmlEnum("SKILLCTG_HEAL")]
        SkillctgHeal
    }
}
