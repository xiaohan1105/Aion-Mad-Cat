using QuestCore.Templates.Patterns.Handlers;
using System.Xml.Serialization;

namespace QuestCore.Templates.Patterns.Hunt
{
    public class HuntPattern : QuestAiPattern
    {
        [XmlElement("h_event_handlers", typeof(HuntEventHandler))]
        public override EventHandlers EventHandlers { get; set; }
    }
}
