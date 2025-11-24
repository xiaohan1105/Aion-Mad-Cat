using AiCore;
using AiCore.Templates.Actions;
using GameWorldServer.Model.Ai.Npc;

namespace GameWorldServer.Model.Ai.Templates.Actions
{
    public class GameDisplaySystemMessage : DisplaySystemMessage
    {
        public override void DoAction(AiAction aiAction, params object[] objects)
        {
            NpcAi npcAi = objects[0] as NpcAi;
            npcAi.DisplaySystemMessage(StringId, AreaName, Param1, Param2, Param3);
        }
    }
}
