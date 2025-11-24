using System.Xml.Serialization;

namespace GameWorldServer.Model.AionObject.Items.Enums
{
    [XmlType(AnonymousType = true)]
    public enum ArmorType
    {
        None = 0,
        [XmlEnum("robe")]
        Robe,
        [XmlEnum("clothes")]
        Cloth,
        [XmlEnum("leather")]
        Leather,
        [XmlEnum("plate")]
        Plate,
        [XmlEnum("no_armor")]
        NoArmor,
        [XmlEnum("chain")]
        Chain
    }
}
