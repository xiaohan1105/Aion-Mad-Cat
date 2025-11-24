using AiCore;
using AiCore.Templates.Actions;
using GameWorldServer.Model.Ai.Npc;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures;

namespace GameWorldServer.Model.Ai.Templates.Actions
{
    public class GameAddHatePoint : AddHatePoint
    {
        public override void DoAction(AiAction aiAction, params object[] objects)
        {
            NpcAi npcAi = objects[0] as NpcAi;
            AiEnv env = objects[1] as AiEnv;
            npcAi.AddHatePoint(env, Target, PointToAdd);
        }
    }
}
