using GameWorldServer.Model.World.Templates.Locations;
using System.Xml.Serialization;

namespace GameWorldServer.Model.World.Templates.Spawns
{
    public class TerritoryPoints
    {
        [XmlArray("move_area_points")]
        [XmlArrayItem("data")]
        public Point2[] MoveAreaPoints;
        [XmlArray("points")]
        [XmlArrayItem("data")]
        public Point3Area[] Points;
        [XmlElement("checksurfacez")]
        public float CheckSurfaceZ;
        public void PostDeserialize()
        {
            foreach (var point in Points)
            {
                point.PostDeserialize();
            }
        }
    }
}
