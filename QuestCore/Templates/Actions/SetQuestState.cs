using QuestCore.Enums;
using System.Xml.Serialization;

namespace QuestCore.Templates.Actions
{
    public class SetQuestState : AAction
    {
        [XmlElement("state")]
        public virtual QuestState State { get; set; }
    }
}
