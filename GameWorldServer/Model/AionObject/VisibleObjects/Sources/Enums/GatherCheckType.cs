using System.Xml.Serialization;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Sources.Enums
{
    public enum GatherCheckType
    {
        [XmlEnum("0")]
        None = 0,
        [XmlEnum("1")]
        EquipedItem = 1,
        [XmlEnum("2")]
        RequiredItem = 2
    }
}
