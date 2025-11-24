using System.Xml.Serialization;

namespace QuestCore.Templates.Actions
{
    public class ShowHtmlPage : AAction
    {
        [XmlElement("page_id")]
        public virtual int? HtmlPageId { get; set; }
        [XmlElement("page")]
        public virtual string HtmlPage { get; set; }
        [XmlElement("page_name")]
        public virtual string HtmlPageName { get; set; }
    }
}
