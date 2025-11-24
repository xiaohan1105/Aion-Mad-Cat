using System.Xml.Serialization;

namespace GameWorldServer.Model.AionObject.Items.Enums
{
    public enum BonusApply
    {
        [XmlEnum("none")]
        None = 0,
        [XmlEnum("equip")]
        OnEquip,
        [XmlEnum("inventory")]
        OnInventory
    }
}
