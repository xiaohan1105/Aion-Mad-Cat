using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace AiCore.Templates.Conditions
{
    public class IsHyperlinkId : ACondition
    {
        [DesignerString("HyperlinkId", "HyperlinkId", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags)]
        [XmlElement("hyperlink_id")]
        public string HyperlinkId { get; set; }

    }
}
