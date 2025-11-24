using QuestCore.Templates.Patterns;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace QuestCore.Templates.Events
{
    public class OnBaseEvent : AOnEvent
    {
        [XmlElement("pattern", typeof(BaseEventPattern))]
        public override List<EventPattern> EventPatterns { get; set; }
    }
}
