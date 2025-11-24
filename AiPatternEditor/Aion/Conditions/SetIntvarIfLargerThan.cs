using AiPatternEditor.Aion.Enums;
using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace AiPatternEditor.Conditions
{
    public class SetIntvarIfLargerThan : ACondition
    {
        [DesignerEnum("intvar_indicator", "intvar_indicator", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, null)]
        [XmlElement("intvar_indicator")]
        public IntvarIndicator IntvarIndicator { get; set; }
        [DesignerInteger("intvar_to_set", "intvar_to_set", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, 0, int.MaxValue, 1, "")]
        [XmlElement("intvar_to_set")]
        public int IntvarToSet { get; set; }
        [DesignerInteger("comparand", "comparand", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, 0, int.MaxValue, 1, "")]
        [XmlElement("comparand")]
        public int Comparand { get; set; }

        public SetIntvarIfLargerThan()
            : base("SetIntvarIfLargerThan", "SetIntvarIfLargerThan")

        {
        }
    }
}
