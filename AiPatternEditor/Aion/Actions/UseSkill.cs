using AiPatternEditor.Aion.Enums;
using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace AiPatternEditor.Actions
{
    public class UseSkill : AAction
    {
        [DesignerEnum("target", "target", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, null)]
        [XmlElement("target")]
        public TargetIndicator TargetIndicator { get; set; }
        [DesignerEnum("skill", "skill", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, null)]
        [XmlElement("skill")]
        public SkillIndicator SkillIndicator { get; set; }
        public UseSkill() : base("UseSkill ", "UseSkill")
        {

        }
    }
}
