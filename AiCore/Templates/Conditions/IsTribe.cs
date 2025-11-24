using AiCore.Templates.Enums;
using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace AiCore.Templates.Conditions
{
    public class IsTribe : ACondition
    {
        [DesignerEnum("target", "target", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, null)]
        [XmlElement("target")]
        public TargetIndicator Target { get; set; }
        [DesignerString("tribe_name", "tribe_name", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags)]
        [XmlElement("tribe_name")]
        public string TribeName { get; set; }

    }
}
