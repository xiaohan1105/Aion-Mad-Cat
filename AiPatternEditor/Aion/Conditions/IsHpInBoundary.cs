using AiPatternEditor.Aion.Enums;
using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace AiPatternEditor.Conditions
{
    public class IsHpInBoundary : ACondition
    {
        [DesignerEnum("who", "who", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, null)]
        [XmlElement("who")]
        public TargetIndicator Who { get; set; }
        [DesignerByte("larger_than", "larger_than", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, 0, 100, 1, "perc")]
        [XmlElement("larger_than")]
        public byte LargerThan { get; set; }
        [DesignerByte("less_than", "less_than", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, 0, 100, 1, "perc")]
        [XmlElement("less_than")]
        public byte LessThan { get; set; }
        public IsHpInBoundary() : base("IsHpInBoundary", "IsHpInBoundary")
        {
        }
    }
}
