using System.Xml.Serialization;

namespace AiCore.Templates.Enums
{
    public enum OrderIndicator
    {
        [XmlEnum("ORDERI_RANDOM")]
        OrderiRandom,
        [XmlEnum("ORDERI_ASCENDING")]
        OrderiAscending,
        [XmlEnum("ORDERI_DESCENDING")]
        OrderiDescending,
    }
}
