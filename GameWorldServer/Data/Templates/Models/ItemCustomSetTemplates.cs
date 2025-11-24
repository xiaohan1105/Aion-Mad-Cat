using Common.Models;
using GameWorldServer.Model.AionObject.Items.Templates;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace GameWorldServer.Data.Templates.Models
{
    [XmlRoot("itemcustomsets")]
    public class ItemCustomSetTemplates : ITemplateFile<ItemCustomSetTemplate>
    {
        [XmlElement("itemcustomset")]
        public List<ItemCustomSetTemplate> Templates { get; set; }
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
