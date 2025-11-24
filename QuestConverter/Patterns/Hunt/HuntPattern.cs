using QuestConverter.Patterns;
using QuestConverter.Patterns.Handlers;
using System.Xml.Serialization;

namespace QuestConverter.Patterns.Hunt
{
    [XmlRoot("quest_ai_h_pattern")]
    public class HuntPattern : QuestAiPattern
    {
        [XmlElement("h_event_handlers")]
        public HuntEventHandler HEventHandlers;
    }
}
