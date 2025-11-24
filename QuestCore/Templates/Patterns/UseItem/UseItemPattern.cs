using QuestCore.Templates.Patterns.Handlers;
using System.Xml.Serialization;

namespace QuestCore.Templates.Patterns.UseItem
{
    public class UseItemPattern : QuestAiPattern
    {
        [XmlElement("ui_event_handlers", typeof(UseItemEventHandler))]
        public override EventHandlers EventHandlers { get; set; }
    }
}
