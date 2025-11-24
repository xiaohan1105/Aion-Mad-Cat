using System.Xml.Serialization;

namespace GameWorldServer.Model.AionObject.Items.Enums
{
    [XmlType(AnonymousType = true)]
    public enum ItemType
    {
        [XmlEnum("normal")]
        Normal = 0,
        [XmlEnum("abyss")]
        Abyssal,
        [XmlEnum("draconic")]
        Draconic,
        [XmlEnum("devanion")]
        Daevanion,
        [XmlEnum("legend")]
        Legend
    }
}
