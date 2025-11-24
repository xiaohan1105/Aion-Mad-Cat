using AiPatternEditor.Aion.Enums;
using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace AiPatternEditor.Conditions
{
    public class IsUser : ACondition
    {
        [DesignerEnum("obj_indicator", "obj_indicator", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, null)]
        [XmlElement("obj_indicator")]
        public TargetIndicator ObjIndicator { get; set; }
        public IsUser()
            : base("IsUser", "IsUser")

        {
        }
    }
}
