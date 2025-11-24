using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace QuestPatternEditor.Aion.Actions
{
    public class ShowHtmlPage : AAction
    {
        [DesignerString("page", "page", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags)]
        [XmlElement("page")]
        public string HtmlPage { get; set; }
        [DesignerString("page_name", "page_name", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags)]
        [XmlElement("page_name")]
        public string HtmlPageName { get; set; }
        public ShowHtmlPage() :base("ShowHtmlPage", "ShowHtmlPage")
        {

        }
    }
}
