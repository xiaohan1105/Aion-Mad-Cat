using AiCore.Templates.Enums;
using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace AiCore.Templates.Conditions
{
    public class SetWorldFlagVar : ACondition
    {
        [DesignerEnum("flagvar_indicator", "flagvar_indicator", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, null)]
        [XmlElement("flagvar_indicator")]
        public FlagvarIndicator FlagvarIndicator { get; set; }
    }
}
