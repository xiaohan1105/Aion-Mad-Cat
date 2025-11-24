using QuestCore.Enums;
using System.Xml.Serialization;

namespace QuestCore.Templates.Conditions
{
    public class IsQuestState : ACondition
    {
        [XmlElement("state")]
        public virtual QuestState State { get; set; }
    }
}
