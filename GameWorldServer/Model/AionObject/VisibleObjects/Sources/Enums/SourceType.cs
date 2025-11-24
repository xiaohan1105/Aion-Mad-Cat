using System.Xml.Serialization;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Sources.Enums
{
    public enum SourceType
    {
        [XmlEnum("vegetable")]
        Vegetable,
        [XmlEnum("noblemetal")]
        Noblemetal,
        [XmlEnum("metal")]
        Metal,
        [XmlEnum("jewelry")]
        Jewelry,
        [XmlEnum("tree")]
        Tree,
        [XmlEnum("plant")]
        Plant,
        [XmlEnum("herb")]
        Herb,
        [XmlEnum("berry")]
        Berry,
        [XmlEnum("fish")]
        Fish,
        [XmlEnum("shell")]
        Shell,
        [XmlEnum("od")]
        Od,
        [XmlEnum("id")]
        Id
    }
}
