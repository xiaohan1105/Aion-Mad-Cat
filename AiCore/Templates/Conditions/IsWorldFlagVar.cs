using AiCore.Templates.Enums;
using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace AiCore.Templates.Conditions
{
    public class IsWorldFlagVar : ACondition
    {
        [DesignerEnum("flagvar_indicator", "flagvar_indicator", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, null)]
        [XmlElement("flagvar_indicator")]
        public virtual FlagvarIndicator FlagvarIndicator { get; set; }
        [DesignerBoolean("flag_expected", "flag_expected", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags)]
        [XmlElement("flag_expected")]
        public virtual bool FlagExpected { get; set; }

    }
}
