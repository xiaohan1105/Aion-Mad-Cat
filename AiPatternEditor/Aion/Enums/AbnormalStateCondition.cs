using System.Xml.Serialization;

namespace AiPatternEditor.Aion.Enums
{
    public enum AbnormalStateCondition
    {
        [XmlEnum("ABNSTATEI_POISON")]
        AbnStateI_Poison = 1,
        [XmlEnum("ABNSTATEI_BLEED")]
        AbnStateI_Bleed = 1 << 1,
        [XmlEnum("ABNSTATEI_PARALYE")]
        AbnStateI_Paralyze = 1 << 2,
        [XmlEnum("ABNSTATEI_SLEEP")]
        AbnStateI_Sleep = 1 << 3,
        [XmlEnum("ABNSTATEI_ROOT")]
        AbnStateI_Root = 1 << 4,
        [XmlEnum("ABNSTATEI_BLIND")]
        AbnStateI_Blind = 1 << 5,
        [XmlEnum("ABNSTATEI_CONFUSE")]
        AbnStateI_Confuse = 1 << 6,
        [XmlEnum("ABNSTATEI_DISEASE")]
        AbnStateI_Disease = 1 << 7,
        [XmlEnum("ABNSTATEI_SILENCE")]
        AbnStateI_Silence = 1 << 8,
        [XmlEnum("ABNSTATEI_FEAR")]
        AbnStateI_Fear = 1 << 9,
        [XmlEnum("ABNSTATEI_CURCE")]
        AbnStateI_Curse = 1 << 10,
        [XmlEnum("ABNSTATEI_CHAOS")]
        AbnStateI_Chaos = 1 << 11,
        [XmlEnum("ABNSTATEI_STUN")]
        AbnStateI_Stun = 1 << 12,
        [XmlEnum("ABNSTATEI_PETRIFICATION")]
        AbnStateI_Petrification = 1 << 13,
        [XmlEnum("ABNSTATEI_STUMBLE")]
        AbnStateI_Stumble = 1 << 14,
        [XmlEnum("ABNSTATEI_STAGGER")]
        AbnStateI_Stagger = 1 << 15,
        [XmlEnum("ABNSTATEI_OPENAERIAL")]
        AbnStateI_OpenAerial = 1 << 16,
        [XmlEnum("ABNSTATEI_SNARE")]
        AbnStateI_Snare = 1 << 17,
        [XmlEnum("ABNSTATEI_SLOW")]
        AbnStateI_Slow = 1 << 18,
        [XmlEnum("ABNSTATEI_SPIN")]
        AbnStateI_Spin = 1 << 19,
        [XmlEnum("ABNSTATEI_BIND")]
        AbnStateI_Bind = 1 << 20,
        [XmlEnum("ABNSTATEI_DEFORM")]
        AbnStateI_Deform = 1 << 21,
        [XmlEnum("ABNSTATEI_CANNOTMOVE")]
        AbnStateI_CannotMove = 1 << 22,
        [XmlEnum("ABNSTATEI_CANNOTFLY")]
        AbnStateI_CannotFly = 1 << 23,
        [XmlEnum("ABNSTATEI_KNOCKBACK")]
        AbnStateI_Knockback = 1 << 24,
        [XmlEnum("ABNSTATEI_UNKSTUN")]
        AbnStateI_UnkStun = 1 << 25,
        [XmlEnum("ABNSTATEI_STUNLIKE")]
        AbnStateI_StunLike = 1 << 26,
        [XmlEnum("ABNSTATEI_FLYING")]
        AbnStateI_Flying = 1 << 27,
        [XmlEnum("ABNSTATEI_NFLYING")]
        AbnStateI_Nflying = 1 << 28,
        [XmlEnum("ABNSTATEI_INVISIBLE")]
        AbnStateI_Invisible = 1 << 29,
        [XmlEnum("ABNSTATEI_SANCTUARY")]
        AbnStateI_Sancuary,
        [XmlEnum("ABNSTATEI_MENTAL_GROUP")]
        AbnStateI_MentalGroup,
        [XmlEnum("ABNSTATEI_STUN_LIKE_GROUP")]
        AbnStateI_StunLikeGroup,
        [XmlEnum("ABNSTATEI_CANNOT_ACT_GROUP")]
        AbnStateI_CannotActGroup,
        [XmlEnum("ABNSTATEI_PHYSICAL_GROUP")]
        AbnStateI_PhysicalGroup,
    }
}
