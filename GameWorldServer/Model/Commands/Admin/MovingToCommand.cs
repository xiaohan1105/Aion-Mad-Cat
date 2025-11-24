using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Ai.Services;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Commands.Attributes;
using GameWorldServer.Model.Commands.Enums;

namespace GameWorldServer.Model.Commands.Admin
{
    [CommandName(CommandType.Admin, "movingto")]
    public sealed class MovingToCommand
    {
        public static void RunCommand(PlayerObject admin, string[] parameters)
        {
            if (admin.Target == null) return;
            var target = admin.Target;
            if (parameters[0] == "me")
            {
                AiWalkService.StopWalking(((NpcObject)target).CreatureController.CreatureAi);
                target.Controller.ChangeTarget(admin);
                ((NpcObject)target).NpcMoveController.MoveToTarget();
            }
            else if (parameters[0] == "way")
            {
                AiWalkService.StopWalking(((NpcObject)target).CreatureController.CreatureAi);
                AiWalkService.StartWalking(((NpcObject)target).NpcController.NpcAi);
            }
            else
            {
                //Vector3F newPos = new Vector3F(admin.Target.Position.Coordinates);
                //newPos.X += float.Parse(parameters[0]);
                //newPos.Y += float.Parse(parameters[1]);
                //newPos.Z += float.Parse(parameters[2]);
                //((NpcMoveController)((Character)target).MoveController).MoveToPoint(newPos);
            }
        }
    }
}
