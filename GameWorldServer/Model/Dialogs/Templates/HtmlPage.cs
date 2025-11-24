using Common.Models;
using Common.Utilities;
using System.Xml.Serialization;

namespace GameWorldServer.Model.Dialogs.Templates
{
    [XmlRoot("htmlpage")]
    public class HtmlPage : ITemplate
    {
        [XmlElement("id")]
        public int Id { get; set; }
        [XmlElement("name")]
        public string Name { get; set; }
        [XmlElement("htmlpagename")]
        public string HtmlPageName;
        public void PostDeserialize()
        {
            Name = Utility.Normalize(Name);
            HtmlPageName = Utility.Normalize(HtmlPageName);
        }
    }
}
