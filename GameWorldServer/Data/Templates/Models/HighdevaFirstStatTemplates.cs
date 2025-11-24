using Common.Models;
using GameWorldServer.Model.Stats.Templates;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace GameWorldServer.Data.Templates.Models
{
    [XmlRoot("client_highdeva_first_stats")]
    public class HighdevaFirstStatTemplates : ITemplateFile<HighdevaFirstStatTemplate>
    {
        [XmlElement("client_highdeva_first_stat")]
        public List<HighdevaFirstStatTemplate> Templates { get; set; }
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
