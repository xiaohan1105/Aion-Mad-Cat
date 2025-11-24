using System.Xml.Serialization;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Pets.Enums
{
    public enum PetFunctionType : short
    {
        [XmlEnum("warehouse")]
        Warehouse = 0,
        [XmlEnum("feeding")]
        Feeding = (64 << 5) | 1,
        [XmlEnum("doping")]
        Doping = (256 << 5) | 2,
        [XmlEnum("looting")]
        Looting = (8 << 5) | 3,
        None = 4,
        [XmlEnum("buff")]
        Buff = 5,
        [XmlEnum("merchant")]
        Merchant = 6
    }
}
