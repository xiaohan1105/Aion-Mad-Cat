using System.Xml.Serialization;

namespace GameWorldServer.Model.World.Templates.Locations
{
    public class Point3Area : Point3
    {
        [XmlElement("moveareaindex")]
        public byte MoveAreaIndex;
    }
}
