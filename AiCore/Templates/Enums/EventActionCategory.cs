using System.Xml.Serialization;

namespace AiCore.Templates.Enums
{
    public enum EventActionCategory
    {
        [XmlEnum("PLANNED")]
        Planned,
        [XmlEnum("DIRECT")]
        Direct,
        [XmlEnum("INSTANT")]
        Instant
    }
}
