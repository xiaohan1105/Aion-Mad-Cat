using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Commands.Attributes;
using GameWorldServer.Model.Commands.Enums;

namespace GameWorldServer.Model.Commands.Admin
{
    [CommandName(CommandType.Admin, "settarget")]
    public sealed class SetTargetCommand
    {
        public static void RunCommand(PlayerObject admin, string[] parameters)
        {
            if (admin.Target == null) return;
            var target = admin.Target;
            if(parameters[0] == "me")
            {
                target.Controller.ChangeTarget(admin);
            }
        }
    }
}
