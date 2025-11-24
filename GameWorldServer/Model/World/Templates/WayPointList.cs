using System.Collections.Generic;
using System.Xml.Serialization;

namespace GameWorldServer.Model.World.Templates
{
    public class WayPointList
    {
        [XmlElement("way_point")]
        public List<WayPosition> WayPoints;
        [XmlIgnore]
        public Dictionary<string, WayPosition> WayPointByName;
        public void PostDeserialize()
        {
            WayPointByName = new Dictionary<string, WayPosition>();
            foreach (var way in WayPoints)
            {
                way.PostDeserialize();
                WayPointByName.Add(way.Name, way);
            }
        }
    }
}
