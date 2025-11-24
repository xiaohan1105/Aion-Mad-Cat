using AiPatternEditor.Aion.Enums;
using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace AiPatternEditor.Conditions
{
    public class IsWorldFlagVar : ACondition
    {
        [DesignerEnum("flagvar_indicator", "flagvar_indicator", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, null)]
        [XmlElement("flagvar_indicator")]
        public FlagvarIndicator FlagvarIndicator { get; set; }
        [DesignerString("flag_expected", "flag_expected", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags)]
        [XmlElement("flag_expected")]
        public string FlagExpected { get; set; }

        public IsWorldFlagVar()
            : base("IsWorldFlagVar", "IsWorldFlagVar")

        {
        }
    }
}
