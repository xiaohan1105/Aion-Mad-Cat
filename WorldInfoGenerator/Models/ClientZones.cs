using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;

namespace WorldInfoGenerator.Models
{
    [XmlRoot("clientzones")]
    public class ClientZones
    {
        [XmlElement("subzones")]
        public SubZones SubZones;
        [XmlElement("attributes")]
        public Attributes Attributes;
        //Fix NPC Pos
        [XmlElement("npc_infos")]
        public NpcInfos NpcInfos;
        [XmlElement("limitareas")]
        public LimitAreas LimitAreas;
        [XmlAnyElement]
        public List<XmlElement> OtherElements;
    }
    #region SubZones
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
    public class SubZone
    {
        [XmlElement("name")]
        public string Name;
        [XmlElement("priority")]
        public byte Priority;
        [XmlElement("string")]
        public string DescriptionName;
        [XmlIgnore]
        public bool BreathArea { get; set; } = false;

        [XmlElement("breath_area")]
        public string BreathAreaSerialize
        {
            get { return this.BreathArea ? "True" : "False"; }
            set
            {
                if (value.Equals("True", StringComparison.OrdinalIgnoreCase))
                    this.BreathArea = true;
                else if (value.Equals("False", StringComparison.OrdinalIgnoreCase))
                    this.BreathArea = false;
                else
                    this.BreathArea = XmlConvert.ToBoolean(value);
            }
        }
        [XmlIgnore]
        public bool PowerArea { get; set; } = false;

        [XmlElement("power_area")]
        public string PowerAreaSerialize
        {
            get { return this.PowerArea ? "True" : "False"; }
            set
            {
                if (value.Equals("True", StringComparison.OrdinalIgnoreCase))
                    this.PowerArea = true;
                else if (value.Equals("False", StringComparison.OrdinalIgnoreCase))
                    this.PowerArea = false;
                else
                    this.PowerArea = XmlConvert.ToBoolean(value);
            }
        }
        [XmlIgnore]
        public bool FatigueSafety { get; set; } = false;

        [XmlElement("fatigue_safety")]
        public string FatigueSafetySerialize
        {
            get { return this.FatigueSafety ? "True" : "False"; }
            set
            {
                if (value.Equals("True", StringComparison.OrdinalIgnoreCase))
                    this.FatigueSafety = true;
                else if (value.Equals("False", StringComparison.OrdinalIgnoreCase))
                    this.FatigueSafety = false;
                else
                    this.FatigueSafety = XmlConvert.ToBoolean(value);
            }
        }
        [XmlElement("points_info")]
        public PointsInfo PointsInfo;
        [XmlElement("key_points")]
        public KeyPoints KeyPoints;
        [XmlElement("map_points")]
        public MapPoints MapPoints;
        [XmlElement("key_link")]
        public List<string> KeyLinks;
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
    public class KeyPoints
    {
        [XmlElement("key_point")]
        public List<KeyPoint> Points;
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
    #endregion
    #region Attributes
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
        [XmlElement("generalarea")]
        public List<GeneralArea> GeneralAreas;
        [XmlElement("floor_info_area")]
        public List<FloorInfoArea> FloorInfoAreas;
        [XmlElement("skillrestrictarea")]
        public List<SkillRestrictArea> SkillRestrictAreas;
        [XmlAnyElement]
        public List<XmlElement> OtherElements;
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
    public class GeneralArea
    {
        [XmlElement("name")]
        public string Name;
        [XmlElement("points_info")]
        public PointsInfo PointsInfo;
    }
    public class FloorInfoArea
    {
        [XmlElement("name")]
        public string Name;
        [XmlElement("priority")]
        public byte Priority;
        [XmlElement("floor")]
        public byte Floor;
        [XmlElement("points_info")]
        public PointsInfo PointsInfo;
    }
    public class SkillRestrictArea
    {
        [XmlElement("name")]
        public string Name;
        [XmlElement("uniqueid")]
        public short UniqueId;
        [XmlElement("points_info")]
        public PointsInfo PointsInfo;
    }
    #endregion
    #region NpcInfos
    public class NpcInfos
    {
        [XmlElement("npc_info")]
        public List<NpcInfo> Infos;
    }
    public class NpcInfo
    {
        [XmlIgnore]
        public bool MoveType { get; set; } = false;

        [XmlElement("movetype")]
        public string MoveTypeSerialize
        {
            get { return this.MoveType ? "True" : "False"; }
            set
            {
                if (value.Equals("True", StringComparison.OrdinalIgnoreCase))
                    this.MoveType = true;
                else if (value.Equals("False", StringComparison.OrdinalIgnoreCase))
                    this.MoveType = false;
                else
                    this.MoveType = XmlConvert.ToBoolean(value);
            }
        }
        [XmlElement("nameid")]
        public int NameId;
        [XmlElement("condition_info")]
        public string ConditionInfo;
        [XmlElement("select_prob")]
        public int SelectProb;
        [XmlElement("pos")]
        public Pos Pos;
    }
    public class Pos
    {
        [XmlElement("x")]
        public float X;
        [XmlElement("y")]
        public float Y;
        [XmlElement("z")]
        public float Z;
    }
    #endregion
    #region LimitAreas
    public class LimitAreas
    {
        [XmlIgnore]
        public bool ReCallIsPossible { get; set; } = false;

        [XmlElement("recall_ispossible")]
        public string ReCallIsPossibleSerialize
        {
            get { return this.ReCallIsPossible ? "True" : "False"; }
            set
            {
                if (value.Equals("True", StringComparison.OrdinalIgnoreCase))
                    this.ReCallIsPossible = true;
                else if (value.Equals("False", StringComparison.OrdinalIgnoreCase))
                    this.ReCallIsPossible = false;
                else
                    this.ReCallIsPossible = XmlConvert.ToBoolean(value);
            }
        }
        [XmlElement("limitarea")]
        public List<LimitArea> Limits;
    }
    public class LimitArea
    {
        [XmlElement("name")]
        public string Name;
        [XmlIgnore]
        public bool Dynamic { get; set; } = false;

        [XmlElement("dynamic")]
        public string DynamicSerialize
        {
            get { return this.Dynamic ? "True" : "False"; }
            set
            {
                if (value.Equals("True", StringComparison.OrdinalIgnoreCase))
                    this.Dynamic = true;
                else if (value.Equals("False", StringComparison.OrdinalIgnoreCase))
                    this.Dynamic = false;
                else
                    this.Dynamic = XmlConvert.ToBoolean(value);
            }
        }
        [XmlIgnore]
        public bool NoRecall { get; set; } = false;

        [XmlElement("norecall")]
        public string NoRecallSerialize
        {
            get { return this.NoRecall ? "True" : "False"; }
            set
            {
                if (value.Equals("True", StringComparison.OrdinalIgnoreCase))
                    this.NoRecall = true;
                else if (value.Equals("False", StringComparison.OrdinalIgnoreCase))
                    this.NoRecall = false;
                else
                    this.NoRecall = XmlConvert.ToBoolean(value);
            }
        }
        [XmlIgnore]
        public bool NoRide { get; set; } = false;

        [XmlElement("noride")]
        public string NoRideSerialize
        {
            get { return this.NoRide ? "True" : "False"; }
            set
            {
                if (value.Equals("True", StringComparison.OrdinalIgnoreCase))
                    this.NoRide = true;
                else if (value.Equals("False", StringComparison.OrdinalIgnoreCase))
                    this.NoRide = false;
                else
                    this.NoRide = XmlConvert.ToBoolean(value);
            }
        }
        [XmlIgnore]
        public bool NoShop { get; set; } = false;

        [XmlElement("noshop")]
        public string NoShopSerialize
        {
            get { return this.NoShop ? "True" : "False"; }
            set
            {
                if (value.Equals("True", StringComparison.OrdinalIgnoreCase))
                    this.NoShop = true;
                else if (value.Equals("False", StringComparison.OrdinalIgnoreCase))
                    this.NoShop = false;
                else
                    this.NoShop = XmlConvert.ToBoolean(value);
            }
        }
        [XmlElement("priority")]
        public byte Priority;
        [XmlElement("points_info")]
        public PointsInfo PointsInfo;
    }
    #endregion
}
