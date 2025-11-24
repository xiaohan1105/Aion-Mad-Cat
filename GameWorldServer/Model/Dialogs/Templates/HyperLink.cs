using Common.Models;
using Common.Utilities;
using System.Xml.Serialization;

namespace GameWorldServer.Model.Dialogs.Templates
{
    [XmlRoot("hyperlink")]
    public class HyperLink : ITemplate
    {
        [XmlElement("id")]
        public int Id { get; set; }
        [XmlElement("name")]
        public string Name { get; set; }
        public void PostDeserialize()
        {
            Name = Utility.Normalize(Name);
        }
    }
}
