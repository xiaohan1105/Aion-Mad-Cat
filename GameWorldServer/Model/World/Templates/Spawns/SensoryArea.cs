using GameWorldServer.Model.World.Templates.Locations;
using System.Xml.Serialization;


namespace GameWorldServer.Model.World.Templates.Spawns
{
    public class SensoryArea
    {
        [XmlArray("points")]
        [XmlArrayItem("data")]
        public Point2[] Points;
        [XmlElement("top")]
        public float Top;
        [XmlElement("bottom")]
        public float Bottom;
        public void PostDeserialize()
        {
            foreach (var point in Points)
            {
                point.PostDeserialize();
            }
        }
    }
}
