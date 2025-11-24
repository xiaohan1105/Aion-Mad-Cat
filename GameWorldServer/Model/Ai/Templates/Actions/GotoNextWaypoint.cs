using AiCore;
using AiCore.Enums;
using AiCore.Templates.Actions;
using GameWorldServer.Model.Ai.Npc;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Ai.Services;

namespace GameWorldServer.Model.Ai.Templates.Actions
{
    public class GameGotoNextWaypoint : GotoNextWaypoint
    {
        public override void DoAction(AiAction aiAction, params object[] objects)
        {
            NpcAi npcAi = objects[0] as NpcAi;
            npcAi.MoveType = Type;
            AiWalkService.GotoNextWayPoint(npcAi);
        }
        public override void DoBreakAction(AiAction aiAction, params object[] objects)
        {
            NpcAi npcAi = objects[0] as NpcAi;
            npcAi.MoveType = AiCore.Templates.Enums.MoveType.MovetypeNotSpecified;
            npcAi.UnSetState(CreatureAiState.GotoWayPoint);
            npcAi.Owner.CreatureController.CreatureMoveController.StopMove();
        }
    }
}
