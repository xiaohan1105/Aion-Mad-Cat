using ServerFilesGenerator.Models.Client.Npcs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace ServerFilesGenerator.Models.Server.Npcs
{
    [XmlRoot(ElementName = "npc_tribe_relations")]
    public class ServerTribes
    {
        [XmlElement("tribe")]
        public List<TribeRelation> TribeRelations = new List<TribeRelation>();
    }
}
