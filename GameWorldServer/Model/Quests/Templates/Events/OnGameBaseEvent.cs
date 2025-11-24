using GameWorldServer.Model.Quests.Templates.Patterns;
using QuestCore.Templates.Events;
using QuestCore.Templates.Patterns;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace GameWorldServer.Model.Quests.Templates.Events
{
    public class OnGameBaseEvent : AOnEvent
    {
        [XmlElement("pattern", typeof(GameEventPattern))]
        public override List<EventPattern> EventPatterns { get; set; }
    }
}
