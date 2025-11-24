using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;
using System.Xml.Serialization;

namespace GeoLevelEditorCore.Models
{
    public class Attributes
    {
        static string[] RejectedElements = new string[] { };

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

        public void PostDeserialize()
        {
            foreach (XmlElement elem in OtherElements)
            {
                Console.WriteLine("Unhandled Item Element in '" + elem.Name);
                Console.ReadLine();
            }
        }

        protected List<XmlElement> GetOtherElements()
        {
            return OtherElements;
        }

        protected string[] GetRejectedElements()
        {
            return RejectedElements;
        }
    }
    public class RadarArea : ZoneInfo
    {
        [XmlElement("name")]
        public string Name;
        [XmlElement("priority")]
        public byte Priority;
        [XmlElement("points_info")]
        public PointsInfo PointsInfo;
        public override string ZoneName => Name;
        public override PointsInfo ZonePointsInfo => PointsInfo;
    }
    public class ItemUseArea : ZoneInfo
    {
        [XmlElement("name")]
        public string Name;
        [XmlElement("points_info")]
        public PointsInfo PointsInfo;
        public override string ZoneName => Name;
        public override PointsInfo ZonePointsInfo => PointsInfo;
    }
    public class MovingCollision : ZoneInfo
    {
        [XmlElement("name")]
        public string Name;
        [XmlElement("points_info")]
        public PointsInfo PointsInfo;
        public override string ZoneName => Name;
        public override PointsInfo ZonePointsInfo => PointsInfo;
    }
    public class PvPZone : ZoneInfo
    {
        [XmlElement("name")]
        public string Name;
        [XmlElement("string")]
        public string DescriptionName;
        [XmlElement("points_info")]
        public PointsInfo PointsInfo;
        public override string ZoneName => Name;
        public override PointsInfo ZonePointsInfo => PointsInfo;
    }
    public class GeneralArea : ZoneInfo
    {
        [XmlElement("name")]
        public string Name;
        [XmlElement("points_info")]
        public PointsInfo PointsInfo;
        public override string ZoneName => Name;
        public override PointsInfo ZonePointsInfo => PointsInfo;
    }
    public class FloorInfoArea : ZoneInfo
    {
        [XmlElement("name")]
        public string Name;
        [XmlElement("priority")]
        public byte Priority;
        [XmlElement("floor")]
        public byte Floor;
        [XmlElement("points_info")]
        public PointsInfo PointsInfo;
        public override string ZoneName => Name;
        public override PointsInfo ZonePointsInfo => PointsInfo;
    }
    public class SkillRestrictArea : ZoneInfo
    {
        [XmlElement("name")]
        public string Name;
        [XmlElement("uniqueid")]
        public short UniqueId;
        [XmlElement("points_info")]
        public PointsInfo PointsInfo;
        public override string ZoneName => Name;
        public override PointsInfo ZonePointsInfo => PointsInfo;
    }
}
