using AiPatternEditor.Aion.Enums;
using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace AiPatternEditor.Actions
{
    public class AttackMostHating : AAction
    {
        [DesignerEnum("skill indicator", "skill indicator", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, null)]
        [XmlElement("skill")]
        public SkillIndicator Skill { get; set; }
        public AttackMostHating() : base("AttackMostHating ", "AttackMostHating")
        {

        }
    }
}
