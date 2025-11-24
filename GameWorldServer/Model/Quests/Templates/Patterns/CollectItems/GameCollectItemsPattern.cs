using GameWorldServer.Model.Quests.Templates.Patterns.Handlers;
using QuestCore.Templates;
using QuestCore.Templates.Patterns.CollectItems;
using QuestCore.Templates.Patterns.Handlers;
using System.Xml.Serialization;

namespace GameWorldServer.Model.Quests.Templates.Patterns.CollectItems
{
    public class GameCollectItemsPattern : QuestAiPattern
    {
        [XmlElement("ci_event_handlers", typeof(GameCollectItemsEventHandler))]
        public override EventHandlers EventHandlers { get; set; }
    }
}
