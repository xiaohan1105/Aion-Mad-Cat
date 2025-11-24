using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;

namespace LevelsFolderGen
{
    [XmlRoot("zonemaps")]
    public class ClientZoneMaps
    {
        [XmlElement("zonemap")]
        public List<ZoneMap> ZoneMaps;
        public int GetSize()
        {
            return ZoneMaps.Count;
        }

        public void PostDeserialize()
        {
            foreach (var zoneMap in ZoneMaps)
            {
                zoneMap.PostDeserialize();
            }
        }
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
        [XmlElement("offset_x")]
        public float? OffsetX;
        [XmlElement("offset_y")]
        public float? OffsetY;
        [XmlElement("map_width")]
        public short? MapWidth;
        [XmlElement("map_height")]
        public short? MapHeight;

        [XmlAnyElement]
        public List<XmlElement> OtherElements;

        public void PostDeserialize()
        {
            Name = Name.ToLower();
            if (WorldWidth == 0) WorldWidth = 3072;
            if (WorldHeight == 0) WorldHeight = 3072;
        }
    }
}
