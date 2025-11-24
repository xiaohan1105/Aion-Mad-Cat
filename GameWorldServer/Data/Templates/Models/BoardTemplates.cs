using Common.Models;
using GameWorldServer.Model.Borad.Templates;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace GameWorldServer.Data.Templates.Models
{
    [XmlRoot("board_bms")]
    public class BoardTemplates : ITemplateFile<BoardTemplate>
    {
        [XmlElement("board_bm")]
        public List<BoardTemplate> Templates { get; set; }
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
