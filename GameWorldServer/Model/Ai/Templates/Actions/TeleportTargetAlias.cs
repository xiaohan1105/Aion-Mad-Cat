using AiCore;
using AiCore.Templates.Actions;
using GameWorldServer.Model.Ai.Npc;

namespace GameWorldServer.Model.Ai.Templates.Actions
{
    public class GameTeleportTargetAlias : TeleportTargetAlias
    {
        public override void DoAction(AiAction aiAction, params object[] objects)
        {
            NpcAi npcAi = objects[0] as NpcAi;
            AiEnv env = objects[1] as AiEnv;
            npcAi.TeleportTargetAlias(env, Target, Alias, ShowFx);
        }
    }
}
