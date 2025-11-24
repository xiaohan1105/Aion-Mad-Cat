using System.Xml.Serialization;

namespace AiPatternEditor.Aion.Enums
{
    public enum TargetIndicator
    {
        [XmlEnum("OBJI_SEEN")]
        ObjiSeen,
        [XmlEnum("OBJI_SELF")]
        ObjiSelf,
        [XmlEnum("OBJI_FRIEND")]
        ObjiFriend,
        [XmlEnum("OBJI_CUR_TARGET")]
        ObjiCurTarget,
        [XmlEnum("OBJI_TALKER")]
        ObjiTalker,
        [XmlEnum("OBJI_CASTER")]
        ObjiCaster,
        [XmlEnum("OBJI_ATTACKER")]
        ObjiAttacker,
        [XmlEnum("OBJI_KILLER")]
        ObjiKiller,
        [XmlEnum("NPCI_SELF")]
        NpciSelf,
        [XmlEnum("OBJI_FLEE_FROM")]
        ObjiFleeFrom,
        [XmlEnum("OBJI_MESSAGE_PARAM")]
        ObjiMessageParam,
        [XmlEnum("OBJI_MESSAGE_SENDER")]
        ObjiMessageSender,
        [XmlEnum("OBJI_EVENT_TARGET")]
        ObjiEventTarget,
        [XmlEnum("OBJI_PARTY_MEMBER")]
        ObjiPartyMember
    }
}
