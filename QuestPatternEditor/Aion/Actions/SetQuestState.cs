using Brainiac.Design.Attributes;
using QuestPatternEditor.Aion.Enums;
using System.Xml.Serialization;

namespace QuestPatternEditor.Aion.Actions
{
    public class SetQuestState : AAction
    {
        [DesignerEnum("state", "state", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, null)]
        [XmlElement("state")]
        public QuestState State { get; set; }
        public SetQuestState() : base("SetQuestState", "SetQuestState")
        {

        }
    }
}
