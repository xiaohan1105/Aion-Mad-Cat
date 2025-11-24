using System.Xml.Serialization;

namespace GameWorldServer.Model.Animations.Enums
{
    public enum AnimType : byte
    {

        [XmlEnum("idle")]
        Idle = 1,
        [XmlEnum("run")]
        Run = 2,
        [XmlEnum("jump")]
        Jump = 3,
        [XmlEnum("rest")]
        Rest = 4,
        [XmlEnum("shop")]
        Shop = 5
    }
}
