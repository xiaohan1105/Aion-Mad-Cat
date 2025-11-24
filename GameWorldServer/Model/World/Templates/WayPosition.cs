using Common.Utilities;
using GameWorldServer.Model.World.Templates.Locations;
using System.Xml.Serialization;

namespace GameWorldServer.Model.World.Templates
{
    public class WayPosition
    {
        [XmlElement("name")]
        public string Name;
        [XmlElement("cutscene_id")]
        public short cutscene_id;
        [XmlElement("fly_path")]
        public string FlyPath;//Default false
        [XmlElement("target_abyss_id")]
        public int TargetAbyssId;
        [XmlElement("cutscene_playtime")]
        public int cutscene_playtime;
        [XmlElement("parent")]
        public string Parent;
        [XmlElement("relpos")]
        public Point3 Relpos;
        [XmlArray("points")]
        [XmlArrayItem("data")]
        public WayPoint[] Points;
        public void PostDeserialize()
        {
            Name = Utility.Normalize(Name);
            if (Points != null)
            {
                for (short i = 0; i < Points.Length; i++)
                {
                    Points[i].PostDeserialize();
                    Points[i].Index = i;
                }
            }
        }
    }
}
