using System.Xml.Serialization;

namespace GameWorldServer.Model.World.Templates.Spawns
{
    public struct SpawnPosition
    {
        [XmlElement("x")]
        public float X;
        [XmlElement("y")]
        public float Y;
        [XmlElement("z")]
        public float Z;
        [XmlElement("moveareaindex")]
        public byte MoveAreaIndex;
    }
}
