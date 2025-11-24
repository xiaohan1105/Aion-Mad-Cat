using System.Xml.Serialization;

namespace GameWorldServer.Model.World.Templates.Locations
{
    public class Point3Dir : Point3
    {
        [XmlElement("dir")]
        public short Dir;
    }
}
