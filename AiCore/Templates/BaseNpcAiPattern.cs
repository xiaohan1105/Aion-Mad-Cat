using System.Xml.Serialization;

namespace AiCore.Templates
{
    public class BaseNpcAiPattern : NpcAiPattern
    {
        [XmlElement("event_handlers", typeof(BaseEventHandlers))]
        public override EventHandlers EventHandlers { get; set; }
        public BaseNpcAiPattern() : base("")
        {
        }
        public BaseNpcAiPattern(string label) : base(label)
        {
            EventHandlers = new BaseEventHandlers();
        }
    }
}
