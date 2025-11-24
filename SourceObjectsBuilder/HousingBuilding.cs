using System.Collections.Generic;
using System.Xml.Serialization;

namespace SourceObjectsBuilder
{
    [XmlRoot("client_housing_buildings")]
    public class HousingBuildings
    {
        [XmlElement("client_housing_building")]
        public List<HousingBuilding> Builds;
    }
    public class HousingBuilding 
    {
        [XmlElement("id")]
        public string Id;
        [XmlElement("name")]
        public string Name;
        [XmlElement("desc")]
        public string Desc;
        [XmlElement("category")]
        public string Category;
        [XmlElement("type")]
        public string Type;
        [XmlElement("size")]
        public string Size;
        [XmlElement("flagscale1")]
        public string FlagScale1;
        [XmlElement("flagscale2")]
        public string FlagScale2;
    }
}
