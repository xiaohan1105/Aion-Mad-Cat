using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace GeoLevelEditorCore.Models
{
    public class LimitAreas
    {
        [XmlElement("recall_ispossible")]
        public bool ReCallIsPossible;
        [XmlElement("limitarea")]
        public List<LimitArea> Limits;
    }
    public class LimitArea : ZoneInfo
    {
        [XmlElement("name")]
        public string Name;
        [XmlElement("dynamic")]
        public bool Dynamic;
        [XmlElement("norecall")]
        public bool NoRecall;
        [XmlElement("noride")]
        public bool NoRide;
        [XmlElement("noshop")]
        public bool NoShop;
        [XmlElement("priority")]
        public byte Priority;
        [XmlElement("points_info")]
        public PointsInfo PointsInfo;
        public override string ZoneName => Name;
        public override PointsInfo ZonePointsInfo => PointsInfo;
    }
}
