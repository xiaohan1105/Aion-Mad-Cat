using QuestConverter.Patterns.Handlers;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace QuestConverter.Patterns.UseItem
{
    [XmlRoot("quest_ai_ui_pattern")]
    public class UseItemPattern : QuestAiPattern
    {
        [XmlElement("ui_event_handlers")]
        public UseItemEventHandler UIEventHandlers;
    }
}
