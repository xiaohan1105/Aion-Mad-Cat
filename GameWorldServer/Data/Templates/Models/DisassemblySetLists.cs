using Common.Models;
using GameWorldServer.Model.AionObject.Items.Templates;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace GameWorldServer.Data.Templates.Models
{
    [XmlRoot("disassemblyitemsetlists")]
    public class DisassemblySetLists : ITemplateFile<DisassemblySetList>
    {
        [XmlElement("disassemblyitemsetlist")]
        public List<DisassemblySetList> Templates { get; set; }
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
