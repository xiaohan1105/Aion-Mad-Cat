using GameWorldServer.Model.Quests.Templates.Patterns.Handlers;
using QuestCore.Templates;
using QuestCore.Templates.Patterns.Handlers;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace GameWorldServer.Model.Quests.Templates
{
    public class GameQuestAiPattern : QuestAiPattern
    {
        [XmlElement("event_handlers", typeof(GameEventHandler))]
        public override EventHandlers EventHandlers { get; set; }
    }
}
