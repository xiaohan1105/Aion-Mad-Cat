using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;

namespace ZonePreViewer.Models
{
    public class Attributes
    {
        [XmlElement("radar_area")]
        public List<RadarArea> RadarAreas;
        [XmlElement("item_use_area")]
        public List<ItemUseArea> ItemUseAreas;
        [XmlElement("movingcollision")]
        public List<MovingCollision> MovingCollisions;
        [XmlElement("pvpzone")]
        public List<PvPZone> PvPZones;

    }
    public class RadarArea
    {
        [XmlElement("name")]
        public string Name;
        [XmlElement("priority")]
        public byte Priority;
        [XmlElement("points_info")]
        public PointsInfo PointsInfo;
    }
    public class ItemUseArea
    {
        [XmlElement("name")]
        public string Name;
        [XmlElement("points_info")]
        public PointsInfo PointsInfo;
    }
    public class MovingCollision
    {
        [XmlElement("name")]
        public string Name;
        [XmlElement("points_info")]
        public PointsInfo PointsInfo;
    }
    public class PvPZone
    {
        [XmlElement("name")]
        public string Name;
        [XmlElement("string")]
        public string DescriptionName;
        [XmlElement("points_info")]
        public PointsInfo PointsInfo;
    }
}
