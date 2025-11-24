using Common.Utilities.Patterns;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Commands.Attributes;
using GameWorldServer.Model.Commands.Enums;
using GameWorldServer.Model.Stats;
using GameWorldServer.Model.Stats.Enums;
using GameWorldServer.Model.Stats.Functions;

namespace GameWorldServer.Model.Commands.Admin
{
    [CommandName(CommandType.Admin, "speed")]
    public sealed class SpeedCommand : Singleton<SpeedCommand>, IStatOwner
    {
        public static void RunCommand(PlayerObject admin, string[] parameters)
        {
            if (parameters.Length < 1)
            {
                admin.SendMessage($"Syntax //speed <percent>");
                return;
            }

            int percent = 1;

            if (int.TryParse(parameters[0], out percent))
            {
                if (percent < 0 || percent > 1000)
                {
                    admin.SendMessage($"Valid values are in 0-1000 range");
                    return;
                }

                admin.CreatureStats.RemoveStat(Instance);
                admin.CreatureStats.AddStatSingle(Instance, new SpeedFunction(StatType.Speed, percent), new SpeedFunction(StatType.FlySpeed, percent));
                admin.CreatureStats.UpdateSpeedInfo();
            }
            else
            {
                admin.SendMessage($"Parameter should number");
            }
        }
    }
    class SpeedFunction : AStatFunction
    {
        static readonly int m_speed = 6000;
        static readonly int m_flySpeed = 9000;
        public SpeedFunction(StatType statName, int value = 1) : base(statName, value)
        {
        }

        public override FunctionType Priority => FunctionType.Set;

        public override void ApplyFunction(ref CreatureStat stat)
        {
            switch (stat.StatName)
            {
                case StatType.Speed:
                    stat.Base = m_speed + (m_speed * m_value) / 100;
                    break;
                case StatType.FlySpeed:
                    stat.Base = m_flySpeed + (m_flySpeed * m_value) / 100;
                    break;
            }
        }
    }
}
