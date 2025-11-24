using Common.Models;
using GameWorldServer.Model.Titles.Templates;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace GameWorldServer.Data.Templates.Models
{
    [XmlRoot("client_titles")]
    public class TitleTemplates : ITemplateFile<TitleTemplate>
    {
        [XmlElement("client_title")]
        public List<TitleTemplate> Templates { get; set; }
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
