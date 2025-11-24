using System.Xml.Serialization;

namespace QuestCore.Templates.Actions
{
    public class StartQuest : AAction
    {
        [XmlElement("quest_id")]
        public virtual int? QuestId { get; set; }

        public override void PostDeserialize()
        {

        }
    }
}
