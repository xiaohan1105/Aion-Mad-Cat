using Common.Models;
using Common.Utilities;
using System.Collections.Generic;
using System.Xml;
using System.Xml.Serialization;

namespace GameWorldServer.Data.Templates.Models
{
    [XmlRoot("zonemaps")]
    public class ClientZoneMaps : ITemplateFile<ZoneMap>
    {
        [XmlElement("zonemap")]
        public List<ZoneMap> Templates { get; set; }
        public int Size => Templates.Count;
        public void PostDeserialize(string fileName)
        {
            foreach (var zoneMap in Templates)
            {
                zoneMap.PostDeserialize();
            }
        }
    }
    public class ZoneMap : ITemplate
    {
        [XmlElement("id")]
        public int Id { get; set; }
        [XmlElement("name")]
        public string Name { get; set; }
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
        public void PostDeserialize()
        {
            Name = Utility.Normalize(Name);
            if (WorldWidth == 0) WorldWidth = 3072;
            if (WorldHeight == 0) WorldHeight = 3072;
        }
    }
}
