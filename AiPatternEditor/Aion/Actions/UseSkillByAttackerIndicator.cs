using AiPatternEditor.Aion.Enums;
using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace AiPatternEditor.Actions
{
    public class UseSkillByAttackerIndicator : AAction
    {
        [DesignerEnum("target", "target", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, null)]
        [XmlElement("target")]
        public AttackerIndicator AttackerIndicator { get; set; }
        [DesignerEnum("skill", "skill", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, null)]
        [XmlElement("skill")]
        public SkillIndicator Skill { get; set; }
        [DesignerInteger("Restricted Range", "Restricted Range", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, 0, int.MaxValue, 1, "Meter")]
        [XmlElement("restricted_range")]
        public int RestrictedRange { get; set; }
        public UseSkillByAttackerIndicator() : base("UseSkillByAttackerIndicator ", "UseSkillByAttackerIndicator")
        {

        }
    }
}
