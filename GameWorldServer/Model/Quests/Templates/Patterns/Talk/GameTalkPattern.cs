using GameWorldServer.Model.Quests.Templates.Patterns.Handlers;
using QuestCore.Templates;
using QuestCore.Templates.Patterns.Handlers;
using System.Xml.Serialization;

namespace GameWorldServer.Model.Quests.Templates.Patterns.Talk
{
    public class GameTalkPattern : QuestAiPattern
    {
        [XmlElement("t_event_handlers", typeof(GameTalkEventHandler))]
        public override EventHandlers EventHandlers { get; set; }
    }
}
