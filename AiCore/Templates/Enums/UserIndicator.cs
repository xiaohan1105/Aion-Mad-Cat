using System.Xml.Serialization;

namespace AiCore.Templates.Enums
{
    public enum UserIndicator
    {
        [XmlEnum("USERI_EVENT_TARGET")]
        UseriEventTarget,
        [XmlEnum("USERI_SEEN")]
        UseriSeen,
        [XmlEnum("USERI_ATTACKER")]
        UseriAttacker,
        [XmlEnum("USERI_CASTER")]
        UseriCaster,
        [XmlEnum("USERI_MASTER")]
        UseriMaster,
        [XmlEnum("USERI_KILLER")]
        UseriKiller,
        [XmlEnum("USERI_TALKER")]
        UseriTalker,
        [XmlEnum("USERI_EVENT_MAKER")]
        UseriEventMaker
    }
}
