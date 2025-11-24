using AiCore.Templates.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Move.Enums;

namespace GameWorldServer.Model.Ai.Enums
{
    public static class MoveTypeExtensions
    {
        public static MovementMask GetMoveMask(this MoveType moveType)
        {
            switch (moveType)
            {
                case MoveType.MovetypeWalk:
                    return MovementMask.NpcWalkFast;
                case MoveType.MovetypeRun:
                    return MovementMask.NpcRunFast;
                default:
                    break;
            }
            return MovementMask.Immediate;
        }
    }
}
