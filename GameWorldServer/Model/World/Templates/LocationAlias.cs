using Common.Utilities;
using GameWorldServer.Model.World.Templates.Locations;
using System.Xml.Serialization;

namespace GameWorldServer.Model.World.Templates
{
    public class LocationAlias
    {
        [XmlElement("name")]
        public string Name;
        [XmlArray("points")]
        [XmlArrayItem("data")]
        public Point3Dir[] Points;
        public void PostDeserialize()
        {
            Name = Utility.Normalize(Name);
            foreach (var point in Points)
            {
                point.PostDeserialize();
            }
        }
    }
}
