using AiPatternEditor.Aion.Enums;
using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace AiPatternEditor.Conditions
{
    public class IsNpc : ACondition
    {
        [DesignerEnum("obj_indicator", "obj_indicator", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, null)]
        [XmlElement("obj_indicator")]
        public TargetIndicator ObjIndicator { get; set; }
        public IsNpc()
            : base("IsNpc", "IsNpc")

        {
        }
    }
}
