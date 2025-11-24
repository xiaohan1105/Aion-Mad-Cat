using QuestConverter.Patterns;
using QuestConverter.Patterns.Handlers;
using System;
using System.Xml.Serialization;

namespace QuestConverter.Patterns.CollectItems
{
    [XmlRoot("quest_ai_ci_pattern")]
    public class CollectItemsPattern : QuestAiPattern
    {
        [XmlElement("ci_event_handlers")]
        public CollectItemsEventHandler CiEventHandlers;
    }
}
