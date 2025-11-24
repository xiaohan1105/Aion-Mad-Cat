using GameWorldServer.Model.Quests.Templates.Patterns.Handlers;
using QuestCore.Templates;
using QuestCore.Templates.Patterns.Handlers;
using System.Xml.Serialization;

namespace GameWorldServer.Model.Quests.Templates.Patterns.Hunt
{
    public class GameHuntPattern : QuestAiPattern
    {
        [XmlElement("h_event_handlers", typeof(GameHuntEventHandler))]
        public override EventHandlers EventHandlers { get; set; }
    }
}
