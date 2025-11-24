using Common.Models;
using GameWorldServer.Model.AionObject.Items.Templates;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace GameWorldServer.Data.Templates.Models
{
    [XmlRoot("disassemblyitemsets")]
    public class DisassemblyItems : ITemplateFile<DisassemblyItem>
    {
        [XmlElement("disassemblyitemset")]
        public List<DisassemblyItem> Templates { get; set; }
        public int Size => Templates.Count;
        public void PostDeserialize(string fileName)
        {
            foreach (var template in Templates)
            {
                template.PostDeserialize();
            }
        }
    }
}
