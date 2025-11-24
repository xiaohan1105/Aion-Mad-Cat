using System.Xml.Serialization;

namespace AiCore.Templates.Enums
{
    public enum ClassIndicator
    {
        [XmlEnum("CLASSI_NONE")]
        ClassiNone,
        [XmlEnum("CLASSI_RANGER")]
        ClassiRanger,
        [XmlEnum("CLASSI_ASSASSIN")]
        ClassiAssassin,
        [XmlEnum("CLASSI_MAGE_GROUP")]
        ClassiMageGroup,
        [XmlEnum("CLASSI_CLERIC_GROUP")]
        ClassiClericGroup,
        [XmlEnum("CLASSI_CHANTER")]
        ClassiChanter,
        [XmlEnum("CLASSI_PRIEST")]
        ClassiPriest,
        [XmlEnum("CLASSI_WARRIOR_GROUP")]
        ClassiWarriorGroup,
        [XmlEnum("CLASSI_KNIGHT")]
        ClassiKnight,
        [XmlEnum("CLASSI_FIGHTER")]
        ClassiFighter,
        [XmlEnum("CLASSI_SCOUT_GROUP")]
        ClassiScoutGroup,
        [XmlEnum("CLASSI_MELEE_GROUP")]
        ClassiMeleeGroup,
        [XmlEnum("CLASSI_CASTER_GROUP")]
        ClassiCasterGroup,
        [XmlEnum("CLASSI_WIZARD")]
        ClassiWizard,
        [XmlEnum("CLASSI_ELEMENTALIST")]
        ClassiElementalist,
        [XmlEnum("CLASSI_ENGINEER_GROUP")]
        ClassiEngineerGroup,
        [XmlEnum("CLASSI_RIDER")]
        ClassiRider,
        [XmlEnum("CLASSI_GUNNER")]
        ClassiGunner,
        [XmlEnum("CLASSI_ARTIST_GROUP")]
        ClassiArtistGroup,
        [XmlEnum("CLASSI_BARD")]
        ClassiBard
    }
}
