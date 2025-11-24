using Common.Models;
using Common.Utilities;
using GameWorldServer.Data;
using System.Xml.Serialization;

namespace GameWorldServer.Model.AionObject.Items.Templates
{
    public class DisassemblySetList : ITemplate
    {
        [XmlElement("id")]
        public int Id { get; set; }
        [XmlElement("name")]
        public string Name { get; set; }
        [XmlArray("disassembly_create_item_list")]
        [XmlArrayItem("data")]
        public DisassembleCreate[] DisassembleCreates;
        public void PostDeserialize()
        {
            Name = Utility.Normalize(Name);
            if (DisassembleCreates != null)
            {
                foreach (var set in DisassembleCreates)
                {
                    set.PostDeserialize();
                }
            }
        }
    }
    public class DisassembleCreate
    {
        [XmlElement("create_")]
        public string Name;
        [XmlElement("num_")]
        public int Num;
        [XmlElement("rate_")]
        public short Rate;//10000 = 100%
        [XmlIgnore]
        public ItemTemplate ItemTemplate;
        public void PostDeserialize()
        {
            Name = Utility.Normalize(Name);
        }
    }
}
