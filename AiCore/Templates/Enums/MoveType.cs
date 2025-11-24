using System.Xml.Serialization;

namespace AiCore.Templates.Enums
{
    public enum MoveType
    {
        [XmlEnum("MOVETYPE_NOT_SPECIFIED")]
        MovetypeNotSpecified,
        [XmlEnum("MOVETYPE_WALK")]
        MovetypeWalk,
        [XmlEnum("MOVETYPE_RUN")]
        MovetypeRun
    }
}
