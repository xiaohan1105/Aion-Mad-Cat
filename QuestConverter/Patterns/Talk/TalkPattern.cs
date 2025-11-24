using QuestConverter.Patterns.Handlers;
using System.Xml.Serialization;

namespace QuestConverter.Patterns.Talk
{
    [XmlRoot("quest_ai_t_pattern")]
    public class TalkPattern : QuestAiPattern
    {
        [XmlElement("t_event_handlers")]
        public TalkEventHandler TEventHandlers;
    }
}
