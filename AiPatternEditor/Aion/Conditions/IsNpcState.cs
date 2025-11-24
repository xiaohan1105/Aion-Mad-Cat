using AiPatternEditor.Aion.Enums;
using AiPatternEditor.Enums;
using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace AiPatternEditor.Conditions
{
    public class IsNpcState : ACondition
    {
        [DesignerEnum("who", "who", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, null)]
        [XmlElement("who")]
        public TargetIndicator Who { get; set; }
        [DesignerEnum("state", "state", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, null)]
        [XmlElement("state")]
        public CreatureAiState State { get; set; }
        public IsNpcState()
            : base("IsNpcState", "IsNpcState")

        {
        }
    }
}
