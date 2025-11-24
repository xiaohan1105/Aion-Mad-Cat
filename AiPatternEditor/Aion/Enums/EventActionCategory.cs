using System.Xml.Serialization;

namespace AiPatternEditor.Aion.Enums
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
