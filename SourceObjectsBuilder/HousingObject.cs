using System.Collections.Generic;
using System.Xml.Serialization;

namespace SourceObjectsBuilder
{
    [XmlRoot("client_housing_objects")]
    public class HousingObjects
    {
        [XmlElement("client_housing_object")]
        public List<HousingObject> Objects;
    }
    public class HousingObject 
    {
        [XmlElement("id")]
        public string Id;
        [XmlElement("name")]
        public string Name;
        [XmlElement("desc")]
        public string Desc;
        [XmlElement("category")]
        public string Category;
        [XmlElement("quality")]
        public string Quality;
        [XmlElement("housing_size_tag")]
        public string HousingSizeTag;
        [XmlElement("type")]
        public string Type;
        [XmlElement("place_area")]
        public string PlaceArea;
        [XmlElement("place_location")]
        public string PlaceLocation;
        [XmlElement("talking_distance")]
        public string TalkingDistance;
    }
}
