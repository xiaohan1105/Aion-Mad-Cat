using AiPatternEditor.Aion.Enums;
using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace AiPatternEditor.Conditions
{
    public class IsObjInAbnormalState : ACondition
    {
        [DesignerEnum("obj", "obj", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, null)]
        [XmlElement("obj")]
        public TargetIndicator Obj { get; set; }
        [DesignerEnum("abnormal_state", "abnormal_state", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, null)]
        [XmlElement("abnormal_state")]
        public AbnormalStateCondition AbnormalStatus { get; set; }
        public IsObjInAbnormalState()
            : base("IsObjInAbnormalState", "IsObjInAbnormalState")

        {
        }
    }
}
