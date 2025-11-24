using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace WorldInfoGenerator.Models
{
    [XmlRoot("zonemaps")]
    public class ClientZoneMaps
    {
        [XmlElement("zonemap")]
        public List<ZoneMap> ZoneMaps;
    }
    public class ZoneMap
    {
        [XmlElement("id")]
        public int id;
        [XmlElement("name")]
        public string Name;
        [XmlElement("world_width")]
        public short WorldWidth;
        [XmlElement("world_height")]
        public short WorldHeight;
        [XmlElement("map_category")]
        public string MapCategory;
    }
}
