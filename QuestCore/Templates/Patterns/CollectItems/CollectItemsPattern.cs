using QuestCore.Templates.Patterns.Handlers;
using System.Xml.Serialization;

namespace QuestCore.Templates.Patterns.CollectItems
{
    public class CollectItemsPattern : QuestAiPattern
    {
        [XmlElement("ci_event_handlers", typeof(CollectItemsEventHandler))]
        public override EventHandlers EventHandlers { get; set; }
    }
}
