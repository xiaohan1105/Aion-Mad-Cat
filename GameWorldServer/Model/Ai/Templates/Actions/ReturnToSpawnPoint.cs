using AiCore;
using AiCore.Templates.Actions;
using GameWorldServer.Model.Ai.Npc;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Move.Enums;

namespace GameWorldServer.Model.Ai.Templates.Actions
{
    public class GameReturnToSpawnPoint : ReturnToSpawnPoint
    {
        public override void DoAction(AiAction aiAction, params object[] objects)
        {
            NpcAi npcAi = objects[0] as NpcAi;
            npcAi.ReturnToSpawnPoint();
        }
    }
}
