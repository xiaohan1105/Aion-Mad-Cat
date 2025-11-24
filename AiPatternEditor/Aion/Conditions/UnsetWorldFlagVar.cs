using AiPatternEditor.Aion.Enums;
using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace AiPatternEditor.Conditions
{
    public class UnsetWorldFlagVar : ACondition
    {
        [DesignerEnum("flagvar_indicator", "flagvar_indicator", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, null)]
        [XmlElement("flagvar_indicator")]
        public FlagvarIndicator FlagvarIndicator { get; set; }

        public UnsetWorldFlagVar()
            : base("UnsetWorldFlagVar", "UnsetWorldFlagVar")

        {
        }
    }
}
