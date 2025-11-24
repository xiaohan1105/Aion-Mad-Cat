using AiCore.Templates.Enums;
using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace AiCore.Templates.Conditions
{
    public class IsNpc : ACondition
    {
        [DesignerEnum("obj_indicator", "obj_indicator", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, null)]
        [XmlElement("obj_indicator")]
        public virtual TargetIndicator ObjIndicator { get; set; }
    }
}
