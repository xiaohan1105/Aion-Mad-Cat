using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Stats.Enums;
using GameWorldServer.Model.Commands.Attributes;
using GameWorldServer.Model.Commands.Enums;

namespace GameWorldServer.Model.Commands.Admin
{
    [CommandName(CommandType.Admin, "heal")]
    public sealed class HealCommand
    {
        public static void RunCommand(PlayerObject admin, string[] parameters)
        {
            if(parameters.Length == 0)
            {
                admin.PlayerStats.IncreaseHealthPoint(StatAction.NaturalHp, admin.CreatureStats.MaxHealthPoint.Value + 1);
                admin.PlayerStats.IncreaseManaPoint(StatAction.NaturalMp, admin.CreatureStats.MaxManaPoint.Value + 1);
            }
            else
            {
                string com = parameters[0];
                switch (com)
                {
                    case "hp":
                        admin.PlayerStats.IncreaseHealthPoint(StatAction.NaturalHp, admin.CreatureStats.MaxHealthPoint.Value + 1);
                        break;
                    case "mp":
                        admin.PlayerStats.IncreaseManaPoint(StatAction.NaturalMp, admin.CreatureStats.MaxManaPoint.Value + 1);
                        break;
                    case "fp":
                        admin.PlayerStats.IncreaseFlyPoint(StatAction.NaturalFp, admin.PlayerStats.MaxFlyPoint.Value + 1);
                        break;
                    default:
                        break;
                }
            }
        }
    }
}
