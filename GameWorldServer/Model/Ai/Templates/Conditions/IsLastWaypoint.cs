using AiCore.Templates.Conditions;
using GameWorldServer.Model.Ai.Npc;

namespace GameWorldServer.Model.Ai.Templates.Conditions
{
    public class GameIsLastWaypoint : IsLastWaypoint
    {
        public override bool Validation(params object[] objects)
        {
            NpcAi npcAi = objects[0] as NpcAi;
            return npcAi.NpcOwner.NpcMoveController.RoutePoints.Length == npcAi.NpcOwner.NpcMoveController.CurrentPoint.Index + 1;
        }
    }
}
