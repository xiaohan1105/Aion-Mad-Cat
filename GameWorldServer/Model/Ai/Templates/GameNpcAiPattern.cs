using AiCore.Templates;
using AiCore.Templates.Events;
using Common.Models;
using GameWorldServer.Model.Ai.Npc;
using System.Xml.Serialization;

namespace GameWorldServer.Model.Ai.Templates
{
    public class GameNpcAiPattern : NpcAiPattern
    {
        [XmlElement("event_handlers", typeof(GameEventHandler))]
        public override EventHandlers EventHandlers { get; set; }
        public bool OnEvent(AOnEvent @event, NpcAi npcAi, AiEnv env)
        {
            if (@event == null) return false;
            return npcAi.AddPatterns(@event.EventPatterns, env);
        }
    }
}
