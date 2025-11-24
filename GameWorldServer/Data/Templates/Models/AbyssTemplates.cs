using Common.Models;
using GameWorldServer.Model.Abyss.Templates;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace GameWorldServer.Data.Templates.Models
{
    [XmlRoot("abysss")]
    public class AbyssTemplates : ITemplateFile<AbyssTemplate>
    {
        [XmlElement("abyss")]
        public List<AbyssTemplate> Templates { get; set; }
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
