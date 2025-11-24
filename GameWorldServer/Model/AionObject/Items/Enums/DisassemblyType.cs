using System.Xml.Serialization;

namespace GameWorldServer.Model.AionObject.Items.Enums
{
    public enum DisassemblyType
    {
        [XmlEnum("0")]
        Regular,
        [XmlEnum("1")]
        Select,
        [XmlEnum("2")]
        Roll,
        [XmlEnum("3")]
        Unk
    }
}
