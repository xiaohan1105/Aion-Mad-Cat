using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;

namespace ZonePreViewer.Models
{
    [XmlRoot("clientzones")]
    public class ClientZones
    {
        [XmlElement("subzones")]
        public SubZones SubZones;
        [XmlElement("attributes")]
        public Attributes Attributes;
        [XmlElement("npc_infos")]
        public NpcInfos NpcInfos;
        [XmlAnyElement]
        public List<XmlElement> OtherElements;
    }
}
