using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace AiPatternEditor.Conditions
{
    public class IsHyperlinkId : ACondition
    {
        [DesignerString("HyperlinkId", "HyperlinkId", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags)]
        [XmlElement("hyperlink_id")]
        public string HyperlinkId { get; set; }

        public IsHyperlinkId()
            : base("IsHyperlinkId", "IsHyperlinkId")

        {
        }
    }
}
