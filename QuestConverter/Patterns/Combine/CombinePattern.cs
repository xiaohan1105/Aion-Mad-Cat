using QuestConverter.Patterns.Handlers;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace QuestConverter.Patterns.Combine
{
    [XmlRoot("quest_ai_co_pattern")]
    public class CombinePattern : QuestAiPattern
    {
        [XmlElement("co_event_handlers")]
        public CombineEventHandlers CoEventHandlers;
    }
}
