using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.World.Services;
using GameWorldServer.Model.Commands.Attributes;
using GameWorldServer.Model.Commands.Enums;

namespace GameWorldServer.Model.Commands.Admin
{
    [CommandName(CommandType.Admin, "geo")]
    public sealed class GeoCommand
    {
        public static void RunCommand(PlayerObject admin, string[] parameters)
        {
            var type = parameters[0];
            switch (type)
            {
                case "z":
                    admin.SendMessage($"Z: {WorldService.Instance.GetZ(admin)}");
                    break;
                case "cansee":
                    if (admin.Target == null) return;
                    admin.SendMessage($"Can see: {WorldService.Instance.CanSee(admin, admin.Target)}");
                    break;
                default:
                    break;
            }
        }
    }
}
