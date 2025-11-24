using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace QuestPatternEditor.Aion.Actions
{
    public class StartQuest : AAction
    {
        [DesignerNulleableInteger("quest_id", "quest_id", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, 0, 2, 1, "Point")]
        [XmlElement("quest_id")]
        public int? QuestId { get; set; }
        public StartQuest() : base("StartQuest ", "StartQuest")
        {

        }
    }
}
