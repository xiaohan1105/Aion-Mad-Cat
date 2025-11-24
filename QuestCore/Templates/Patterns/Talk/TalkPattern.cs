using QuestCore.Templates.Patterns.Handlers;
using System.Xml.Serialization;

namespace QuestCore.Templates.Patterns.Talk
{
    public class TalkPattern : QuestAiPattern
    {
        [XmlElement("t_event_handlers", typeof(TalkEventHandler))]
        public override EventHandlers EventHandlers { get; set; }
    }
}
