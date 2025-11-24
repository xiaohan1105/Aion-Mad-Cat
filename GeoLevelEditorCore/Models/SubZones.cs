using GeoLevelEditorCore.Util;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using System.Xml.Serialization;

namespace GeoLevelEditorCore.Models
{
    public class SubZones
    {
        [XmlElement("subzone")]
        public List<SubZone> Zones;
        public void PostDeserialize()
        {
            //Sort with Priority
            Zones.Sort();
        }
    }
    public class SubZone : ZoneInfo, IComparable<SubZone>
    {
        [XmlElement("name")]
        public string Name;
        [XmlElement("priority")]
        public byte Priority;
        [XmlElement("string")]
        public string DescriptionName;
        [XmlElement("breath_area")]
        public bool BreathArea = false;
        [XmlElement("power_area")]
        public bool PowerArea = false;
        [XmlElement("fatigue_safety")]
        public bool FatigueSafety = false;
        [XmlElement("points_info")]
        public PointsInfo PointsInfo;
        [XmlElement("key_points")]
        public KeyPoints KeyPoints;
        [XmlElement("map_points")]
        public MapPoints MapPoints;
        [XmlElement("key_link")]
        public List<string> KeyLinks;
        public override string ZoneName => Name;
        public override PointsInfo ZonePointsInfo => PointsInfo;

        public int CompareTo([AllowNull] SubZone other)
        {
            return -this.Priority.CompareTo(other.Priority);
        }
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
        public void PostDeserialize()
        {
            Points.PostDeserialize();
        }
        public bool IsInside(float x, float y, float z = -1)
        {
            return MathUtil.PointIsInPolygon(x, y, Points.PointsData) && (z != -1 ? (z <= Top && z >= Bottom) : true);
        }
        public bool ZonaIsInside(float minX, float minY, float maxX, float maxY)
        {
            foreach (var point in Points.Datas)
            {
                if (point.X >= minX && point.X <= maxX && point.Y >= minY && point.Y <= maxY)
                {
                    return true;
                }
            }
            return false;
        }
    }
    public class Points
    {
        [XmlElement("data")]
        public List<Data> Datas;
        [XmlIgnore]
        public Vector2[] PointsData;
        public void PostDeserialize()
        {
            PointsData = new Vector2[Datas.Count];
            for (int i = 0; i < Datas.Count; i++)
            {
                PointsData[i] = new Vector2(Datas[i].X, Datas[i].Y);
            }
        }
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
        [XmlIgnore]
        public Vector3[] PointsData;
        public void PostDeserialize()
        {
            PointsData = new Vector3[Points.Count];
            for (int i = 0; i < Points.Count; i++)
            {
                PointsData[i] = new Vector3(Points[i].X, Points[i].Y, Points[i].Z);
            }
        }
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
    public class KeyPoints
    {
        [XmlElement("key_point")]
        public List<KeyPoint> Points;
        [XmlIgnore]
        public Vector3[] PointsData;
        public void PostDeserialize()
        {
            PointsData = new Vector3[Points.Count];
            for (int i = 0; i < Points.Count; i++)
            {
                PointsData[i] = new Vector3(Points[i].X, Points[i].Y, Points[i].Z);
            }
        }
    }
    public class KeyPoint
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
}
