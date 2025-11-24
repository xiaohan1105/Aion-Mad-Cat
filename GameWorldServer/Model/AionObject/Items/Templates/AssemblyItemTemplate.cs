using Common.Models;
using Common.Utilities;
using System.Xml.Serialization;

namespace GameWorldServer.Model.AionObject.Items.Templates
{
    public class AssemblyItemTemplate : ITemplate
    {
        [XmlElement("id")]
        public int Id { get; set; }
        [XmlElement("name")]
        public string Name { get; set; }
        [XmlElement("part_critical_prob")]
        public int PartCriticalProb;
        [XmlElement("part_critical_name")]
        public string PartCriticalName;
        [XmlArray("assemble_parts")]
        [XmlArrayItem("data")]
        public AssemblyItemPart[] AssembleParts;
        public void PostDeserialize()
        {
            Name = Utility.Normalize(Name);
            PartCriticalName = Utility.Normalize(PartCriticalName);
            if (AssembleParts != null)
            {
                foreach (var part in AssembleParts)
                {
                    part.PostDeserialize();
                }
            }
        }
    }
    public class AssemblyItemPart
    {
        [XmlElement("part_item")]
        public string PartItem;
        [XmlElement("part_item_num")]
        public long PartItemNum = 1;
        public void PostDeserialize()
        {
            PartItem = Utility.Normalize(PartItem);
        }
    }
}
