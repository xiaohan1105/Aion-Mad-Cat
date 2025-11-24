using AiCore.Templates;
using AiCore.Templates.Events;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace GameWorldServer.Model.Ai.Templates.Events
{
    public class OnGameBaseEvent : AOnEvent
    {
        [XmlElement("pattern", typeof(GameEventPattern))]
        public override List<EventPattern> EventPatterns { get; set; }
        public OnGameBaseEvent() : base(null, null)
        {
        }

        public override void PostDeserialize()
        {
            base.PostDeserialize();
        }
    }
}
