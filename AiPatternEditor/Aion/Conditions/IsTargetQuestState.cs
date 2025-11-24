using AiPatternEditor.Aion.Enums;
using AiPatternEditor.Enums;
using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace AiPatternEditor.Conditions
{
    public class IsTargetQuestState : ACondition
    {
        [DesignerEnum("target", "target", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, null)]
        [XmlElement("target")]
        public TargetIndicator Target { get; set; }
        [DesignerInteger("quest_id", "quest_id", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, 0, int.MaxValue, 1, "Milli Sec")]
        [XmlElement("quest_id")]
        public int QuestId { get; set; }
        [DesignerEnum("quest_progress", "quest_progress", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, null)]
        [XmlElement("quest_progress")]
        public QuestState QuestProgress { get; set; }

        public IsTargetQuestState()
            : base("IsTargetQuestState", "IsTargetQuestState")

        {
        }
    }
}
