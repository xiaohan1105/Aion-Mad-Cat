using Brainiac.Design.Attributes;
using QuestPatternEditor.Aion.Enums;
using System.Xml.Serialization;

namespace QuestPatternEditor.Aion.Conditions
{
    public class IsQuestState : ACondition
    {
        [DesignerEnum("state", "state", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, null)]
        [XmlElement("state")]
        public QuestState State { get; set; }
        public IsQuestState() : base("IsQuestState", "IsQuestState")
        {

        }
    }
}
