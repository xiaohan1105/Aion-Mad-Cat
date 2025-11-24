using QuestCore.Templates.Patterns.Handlers;
using System;
using System.Xml.Serialization;

namespace QuestCore.Templates
{
    public class BaseQuestAiPattern : QuestAiPattern
    {
        [XmlElement("event_handlers", typeof(BaseEventHandlers))]
        public override EventHandlers EventHandlers { get; set; }
    }
}
