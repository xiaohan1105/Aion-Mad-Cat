using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace WorldInfoGenerator.Models
{
    [XmlRoot("npc_clients")]
    public class ClientNpcs
    {
        [XmlElement("npc_client")]
        public List<NpcTemplate> Templates;
    }
    public class NpcTemplate
    {
        [XmlElement("id")]
        public int ID;
        [XmlElement("name")]
        public string Name;
        [XmlElement("desc")]
        public string Description;
    }
}
