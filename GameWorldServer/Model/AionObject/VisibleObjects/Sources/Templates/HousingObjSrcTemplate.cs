using GameWorldServer.Model.AionObject.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Sources.Enums;
using System.Xml.Serialization;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Sources.Templates
{
    public class HousingObjSrcTemplate : ASourceTemplate
    {
        [XmlElement("category")]
        public SourceCategory Category;
        [XmlElement("quality")]
        public QualityType Quality;
        [XmlElement("housing_size_tag")]
        public string HousingSizeTag;
        [XmlElement("type")]
        public string Type;
        [XmlElement("place_area")]
        public string PlaceArea;
        [XmlElement("place_location")]
        public string PlaceLocation;
        [XmlElement("talking_distance")]
        public float TalkingDistance;
    }
}
