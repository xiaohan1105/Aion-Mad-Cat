using AiPatternEditor.Aion.Enums;
using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace AiPatternEditor.Conditions
{
    public class IsInAbnormalState : ACondition
    {
        [DesignerEnum("state", "state", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, null)]
        [XmlElement("state")]
        public AbnormalStateCondition State { get; set; }
        public IsInAbnormalState() : base("IsInAbnormalState", "IsInAbnormalState")
        {
        }
    }
}
