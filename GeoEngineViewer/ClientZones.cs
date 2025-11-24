using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;
using System.Xml.Serialization;
using static GeoEngineViewer.ZoneMeshService;

namespace GeoEngineViewer
{
    [XmlRoot("clientzones")]
    public class ClientZones : IGameWorldTemplateFile
    {
        [XmlElement("subzones")]
        public SubZones SubZones;
        [XmlElement("attributes")]
        public Attributes Attributes;
        [XmlAnyElement]
        public List<XmlElement> OtherElements;
        public int GetSize()
        {
            return SubZones.Zones.Count;
        }

        public void PostDeserialize()
        {
            SubZones.PostDeserialize();
        }
    }
}
