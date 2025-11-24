using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using System.Xml.Serialization;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Templates
{
    public class StartPointTemplate
    {
        [XmlAttribute("race")]
        public Race Race;
        [XmlAttribute("world_id")]
        public int WorldId;
        [XmlAttribute("x")]
        public float X;
        [XmlAttribute("y")]
        public float Y;
        [XmlAttribute("z")]
        public float Z;
        [XmlAttribute("h")]
        public byte Heading;
    }
}
