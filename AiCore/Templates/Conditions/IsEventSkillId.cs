using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace AiCore.Templates.Conditions
{
    public class IsEventSkillId : ACondition
    {
        [DesignerString("skill_id", "skill_id", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags)]
        [XmlElement("skill_id")]
        public virtual string SkillId { get; set; }
    }
}
