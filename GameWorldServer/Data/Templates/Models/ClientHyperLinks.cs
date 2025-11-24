using Common.Models;
using GameWorldServer.Model.Dialogs.Templates;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace GameWorldServer.Data.Templates.Models
{
    [XmlRoot("hyperlinks")]
    public class ClientHyperLinks : ITemplateFile<HyperLink>
    {
        [XmlElement("hyperlink")]
        public List<HyperLink> Templates { get; set; }

        public int Size => Templates.Count;

        public void PostDeserialize(string fileName)
        {
            foreach (var link in Templates)
            {
                link.PostDeserialize();
            }
        }
    }
}
