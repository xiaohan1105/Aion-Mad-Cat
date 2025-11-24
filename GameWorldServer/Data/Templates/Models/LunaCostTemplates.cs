using Common.Models;
using GameWorldServer.Model.Luna.Templates;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace GameWorldServer.Data.Templates.Models
{
    [XmlRoot("client_luna_costs")]
    public class LunaCostTemplates : ITemplateFile<LunaCostTemplate>
    {
        [XmlElement("client_luna_cost")]
        public List<LunaCostTemplate> Templates { get; set; }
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
