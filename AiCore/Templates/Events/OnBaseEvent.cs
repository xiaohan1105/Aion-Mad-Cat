using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;

namespace AiCore.Templates.Events
{
    public class OnBaseEvent : AOnEvent
    {
        [XmlElement("pattern", typeof(BaseEventPattern))]
        public override List<EventPattern> EventPatterns { get; set; }
        public OnBaseEvent() : this(null, null)
        {

        }
        public OnBaseEvent([CallerMemberName] string propertyName = "") : this(propertyName, null)
        {
            Label = propertyName;
        }
        public OnBaseEvent(string label, string description) : base(label, description)
        {
            EventPatterns = new List<EventPattern>();
        }
        public override void PostDeserialize()
        {
            base.PostDeserialize();
        }
    }
}
