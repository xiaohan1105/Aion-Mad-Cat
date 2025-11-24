using QuestCore.Templates.Patterns.Handlers;
using System.Xml.Serialization;

namespace QuestCore.Templates.Patterns.Combines
{
    public class CombinePattern : QuestAiPattern
    {
        [XmlElement("co_event_handlers", typeof(CombineEventHandler))]
        public override EventHandlers EventHandlers { get; set; }
    }
}
