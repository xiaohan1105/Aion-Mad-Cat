using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Commands.Attributes;
using GameWorldServer.Model.Commands.Enums;
using GameWorldServer.Model.Time.Services;

namespace GameWorldServer.Model.Commands.Admin
{
    [CommandName(CommandType.Admin, "time")]
    public sealed class TimeCommand
    {
        public static void RunCommand(PlayerObject admin, string[] parameters)
        {
            int time = GameTimeService.Instance.Hour;
            int min = GameTimeService.Instance.Minute;
            int hour;
            if (!int.TryParse(parameters[0], out hour))
            {
                switch (parameters[0].ToLower())
                {
                    case "night":
                        hour = 22;
                        break;
                    case "dusk":
                        hour = 18;
                        break;
                    case "day":
                        hour = 9;
                        break;
                    case "dawn":
                        hour = 4;
                        break;
                    default:
                        break;
                }
            }
            if (hour < 0 || hour > 23)
            {
                admin.SendMessage("A day have only 24 hours!\n" + "Min value : 0 - Max value : 23");
                return;
            }
            time = hour - time;
            time = GameTimeService.Instance.Time + (60 * time) - min;

            GameTimeService.Instance.ReloadTime(time);

            admin.SendMessage("You changed the time to " + parameters[0] + ".");
        }
    }
}
