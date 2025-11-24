using Brainiac.Design.Attributes;
using Brainiac.Design.FlexibleProperties;
using System.Xml.Serialization;

namespace QuestPatternEditor.Aion.Conditions
{
    public class IsHyperlink : ACondition
    {
        [DesignerString("link", "link", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags)]
        [XmlElement("link")]
        public string LinkName { get; set; }
        public IsHyperlink() : base("IsHyperlink", "IsHyperlink")
        {

        }
    }
}
