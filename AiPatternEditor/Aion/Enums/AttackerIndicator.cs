using System.Xml.Serialization;

namespace AiPatternEditor.Aion.Enums
{
    public enum AttackerIndicator
    {
        [XmlEnum("ATTACKERI_RANDOM_ONE")]
        AttackeriRandomOne,
        [XmlEnum("ATTACKERI_RANDOM_ONE_EXCEPT_CURRENT_TARGET")]
        AttackeriRandomOneExceptCurrentTarget,
        [XmlEnum("ATTACKERI_HAS_MOST_HP")]
        AttackeriHasMostHp,
        [XmlEnum("ATTACKERI_HAS_LOWEST_HP")]
        AttackeriHasLowestHp,
        [XmlEnum("ATTACKERI_SECOND_HATING")]
        AttackeriSecondHating,
        [XmlEnum("ATTACKERI_THIRD_HATING")]
        AttackeriThirdHating,
    }
}
