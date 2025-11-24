using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace ZonePreViewer.Models
{
    public class SubZones
    {
        [XmlElement("subzone")]
        public List<SubZone> Zones;
    }
    public class SubZone
    {
        [XmlElement("name")]
        public string Name;
        [XmlElement("priority")]
        public byte Priority;
        [XmlElement("string")]
        public string DescriptionName;
        [XmlElement("breath_area")]
        public XmlBoolean _breathArea = XmlBoolean.FALSE;
        [XmlIgnore]
        public bool BreathArea { get => (byte)_breathArea == 1; }
        [XmlElement("power_area")]
        public XmlBoolean _powerArea = XmlBoolean.FALSE;
        [XmlIgnore]
        public bool PowerArea { get => (byte)_powerArea == 1; }
        [XmlElement("fatigue_safety")]
        public XmlBoolean _fatigueSafety = XmlBoolean.FALSE;
        [XmlIgnore]
        public bool FatigueSafety { get => (byte)_fatigueSafety == 1; }
        [XmlElement("points_info")]
        public PointsInfo PointsInfo;
        [XmlElement("map_points")]
        public MapPoints MapPoints;
    }
    public class PointsInfo
    {
        [XmlElement("type")]
        public PointsType PointsType;
        [XmlElement("points")]
        public Points Points;
        [XmlElement("botton")]
        public float Bottom;
        [XmlElement("top")]
        public float Top;
    }
    public class Points
    {
        [XmlElement("data")]
        public List<Data> Datas;
    }
    public class Data
    {
        [XmlElement("x")]
        public float X;
        [XmlElement("y")]
        public float Y;
    }
    public class MapPoints
    {
        [XmlElement("map_point")]
        public List<MapPoint> Points;
    }
    public class MapPoint
    {
        [XmlElement("x")]
        public float X;
        [XmlElement("y")]
        public float Y;
        [XmlElement("z")]
        public float Z;
    }
    public enum PointsType
    {
        [XmlEnum("polygon")]
        Polygon,
        [XmlEnum("sphere")]
        Sphere,
    }
    [XmlType(AnonymousType = true)]
    public enum XmlBoolean : byte
    {
        [XmlEnum("FALSE")]
        FALSE = 0,
        [XmlEnum("TRUE")]
        TRUE = 1
    }
}
