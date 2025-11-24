using AiCore;
using AiCore.Templates.Actions;
using GameWorldServer.Model.Ai.Npc;

namespace GameWorldServer.Model.Ai.Templates.Actions
{
    public class GameBroadcastMessageToParty : BroadcastMessageToParty
    {
        public override void DoAction(AiAction aiAction, params object[] objects)
        {
            NpcAi npcAi = objects[0] as NpcAi;
            AiEnv env = objects[1] as AiEnv;
            npcAi.BroadcastMessageToParty(env, MessageType, Param1, Param2, Param3, ParamObj);
        }
    }
}
