using GameWorldServer.Model.AionObject.VisibleObjects.Creatures;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Commands.Attributes;
using GameWorldServer.Model.Commands.Enums;
using System.Text.RegularExpressions;

namespace GameWorldServer.Model.Commands.Admin
{
    [CommandName(CommandType.Admin, "damage")]
    public sealed class DamageCommand
    {
        public static void RunCommand(PlayerObject admin, string[] parameters)
        {
            if(admin.Target != null && admin.Target is ACreatureObject)
            {
                string value = parameters[0];
                int damage = 0;
                Match m = Regex.Match(value, @"(\d+)\%$");
                if (m.Success)
                {
                    int perc = int.Parse(m.Groups[1].Value);
                    if(perc < 100)
                    {
                        damage = (int)((perc / 100f) * ((ACreatureObject)admin.Target).CreatureStats.MaxHealthPoint.Value);
                    }
                    else
                    {
                        damage = ((ACreatureObject)admin.Target).CreatureStats.MaxHealthPoint.Value + 1;
                    }
                    ((ACreatureObject)admin.Target).AttackController.OnAttacked(admin, damage);
                }
                else if(int.TryParse(value, out damage))
                {
                    ((ACreatureObject)admin.Target).AttackController.OnAttacked(admin, damage);
                }
            }
        }
    }
}
