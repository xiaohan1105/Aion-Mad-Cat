using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Commands.Attributes;
using GameWorldServer.Model.Commands.Enums;

namespace GameWorldServer.Model.Commands.Admin
{
    [CommandName(CommandType.Admin, "gps")]
    public sealed class GpsCommand
    {
        public static void RunCommand(PlayerObject admin, string[] parameters)
        {
            if(admin.Target != null)
            {
                admin.SendMessage(admin.Target.ModelId + " | " + admin.Target.WorldPosition.ToString());
            }
            else
            {
                admin.SendMessage(admin.WorldPosition.ToString());
            }
        }
    }
}
