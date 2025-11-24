using Common.Models;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Jumping.Templates;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace GameWorldServer.Data.Templates.Models
{
    [XmlRoot("jumping_titles")]
    public class JumpingTitles : ITemplateFile<JumpingTitle>
    {
        [XmlElement("jumping_title")]
        public List<JumpingTitle> Templates { get; set; }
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
