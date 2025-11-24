using AiCore.Templates.Enums;
using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace AiCore.Templates.Conditions
{
    public class IsEventSkillCategory : ACondition
    {
        [DesignerEnum("skill_category", "skill_category", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, null)]
        [XmlElement("skill_category")]
        public virtual SkillCategoryCondition SkillCategory { get; set; }
    }
}
