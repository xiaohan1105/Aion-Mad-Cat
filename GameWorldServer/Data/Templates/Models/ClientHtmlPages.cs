using Common.Models;
using GameWorldServer.Model.Dialogs.Templates;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace GameWorldServer.Data.Templates.Models
{
    [XmlRoot("htmlpages")]
    public class ClientHtmlPages : ITemplateFile<HtmlPage>
    {
        [XmlElement("htmlpage")]
        public List<HtmlPage> Templates { get; set; }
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
