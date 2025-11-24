using Common.Models;
using GameWorldServer.Model.AionObject.Items.Templates;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace GameWorldServer.Data.Templates.Models
{
    [XmlRoot("item_multi_returns")]
    public class MultiReturnTemplates : ITemplateFile<MultiReturnTemplate>
    {
        [XmlElement("item_multi_return")]
        public List<MultiReturnTemplate> Templates { get; set; }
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
