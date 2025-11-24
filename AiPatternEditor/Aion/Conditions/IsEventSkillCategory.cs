using AiPatternEditor.Aion.Enums;
using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace AiPatternEditor.Conditions
{
    public class IsEventSkillCategory : ACondition
    {
        [DesignerEnum("skill_category", "skill_category", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, null)]
        [XmlElement("skill_category")]
        public SkillCategoryCondition SkillCategory { get; set; }
        public IsEventSkillCategory() : base("IsEventSkillCategory", "IsEventSkillCategory")
        {
        }
    }
}
