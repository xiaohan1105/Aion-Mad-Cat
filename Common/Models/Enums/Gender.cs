using System.Xml.Serialization;

namespace Common.Models.Enums
{
    public enum Gender : byte
    {
        [XmlEnum("male")]
        Male = 0,
        [XmlEnum("female")]
        Female,
        [XmlEnum("all")]
        All
    }
}
