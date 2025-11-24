using AiCore;
using AiCore.Enums;
using AiCore.Templates.Actions;
using GameWorldServer.Model.Ai.Npc;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Ai.Services;

namespace GameWorldServer.Model.Ai.Templates.Actions
{
    public class GameGotoWaypoint : GotoWaypoint
    {
        public override void DoAction(AiAction aiAction, params object[] objects)
        {
            var npcAi = objects[0] as NpcAi;
            npcAi.MoveType = MoveType;
            npcAi.SetState(CreatureAiState.GotoWayPoint);
            if (AiWalkService.StartWalking(npcAi, Waypoint))
            {
                aiAction.Status = AiActionStatus.Running;
            }
            else aiAction.Status = AiActionStatus.Failed;
        }
        public override void DoBreakAction(AiAction aiAction, params object[] objects)
        {
            var npcAi = objects[0] as NpcAi;
            npcAi.MoveType = AiCore.Templates.Enums.MoveType.MovetypeNotSpecified;
            npcAi.UnSetState(CreatureAiState.GotoWayPoint);
            npcAi.Owner.CreatureController.CreatureMoveController.StopMove();
        }
    }
}
