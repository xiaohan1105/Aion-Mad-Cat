using GameWorldServer.Model.Quests.Templates.Patterns.Handlers;
using QuestCore.Templates;
using QuestCore.Templates.Patterns.Handlers;
using System.Xml.Serialization;


namespace GameWorldServer.Model.Quests.Templates.Patterns.Combines
{
    public class GameCombinePattern : QuestAiPattern
    {
        [XmlElement("co_event_handlers", typeof(GameCombineEventHandler))]
        public override EventHandlers EventHandlers { get; set; }
    }
}
