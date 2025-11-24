using AiCore.Templates.Enums;
using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace AiCore.Templates.Conditions
{
    public class IsHpLowerThan : ACondition
    {
        [DesignerEnum("who", "who", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, null)]
        [XmlElement("who")]
        public TargetIndicator Who { get; set; }
        [DesignerByte("less_than", "less_than", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, 0, 100, 1, "perc")]
        [XmlElement("percent")]
        public byte Percent { get; set; }

    }
}
