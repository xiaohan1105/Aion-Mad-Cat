using AiPatternEditor.Aion.Enums;
using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace AiPatternEditor.Conditions
{
    public class IsSkillCountLeft : ACondition
    {
        [DesignerEnum("skill", "skill", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, null)]
        [XmlElement("skill")]
        public SkillIndicator Skill { get; set; }

        public IsSkillCountLeft()
            : base("IsSkillCountLeft", "IsSkillCountLeft")

        {
        }
    }
}
