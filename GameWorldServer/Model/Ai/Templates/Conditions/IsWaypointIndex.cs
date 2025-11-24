using AiCore.Templates.Conditions;
using GameWorldServer.Model.Ai.Npc;
using System.Xml.Serialization;

namespace GameWorldServer.Model.Ai.Templates.Conditions
{
    public class GameIsWaypointIndex : IsWaypointIndex
    {
        public override bool Validation(params object[] objects) => ((NpcAi)objects[0]).NpcOwner.NpcMoveController.CurrentPoint?.Index == Index;
    }
}
