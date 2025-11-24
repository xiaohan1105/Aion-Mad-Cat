using AiCore;
using AiCore.Templates.Actions;
using GameWorldServer.Model.Ai.Npc;

namespace GameWorldServer.Model.Ai.Templates.Actions
{
    public class GameSay : Say
    {
        public override void DoAction(AiAction aiAction, params object[] objects)
        {
            NpcAi npcAi = objects[0] as NpcAi;
            AiEnv env = objects[1] as AiEnv;
            var target = env.GetUser(User);
            if (target != null)
            {
                npcAi.NpcOwner.NpcController.Say(StringId, target);
            }
        }
    }
}
