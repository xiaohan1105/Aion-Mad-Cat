using AiCore;
using AiCore.Templates.Actions;
using GameWorldServer.Model.Ai.Npc;
using System.Xml.Serialization;

namespace GameWorldServer.Model.Ai.Templates.Actions
{
    public class GameShoutToAll : ShoutToAll
    {
        public override void DoAction(AiAction aiAction, params object[] objects)
        {
            NpcAi npcAi = objects[0] as NpcAi;
            npcAi.NpcOwner.NpcController.SayToAllStr(StringId, ChatType.Shout);
        }
    }
}
