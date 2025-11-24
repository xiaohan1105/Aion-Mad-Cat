using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Commands.Attributes;
using GameWorldServer.Model.Commands.Enums;
using GameWorldServer.Model.Stats.Enums;
using GameWorldServer.Model.Stats.Functions;
using System;
using System.Collections.Generic;

namespace GameWorldServer.Model.Commands.Admin
{
    [CommandName(CommandType.Admin, "attrbonus")]
    public sealed class AttrBonusCommand
    {
        public static void RunCommand(PlayerObject admin, string[] parameters)
        {
            StatType stat = (StatType)Enum.Parse(typeof(StatType), parameters[0], true);
            int value = int.Parse(parameters[1]);

            if (stat == StatType.Speed) value = (value * 6000 + 6000) / 100;
            if (stat == StatType.FlySpeed) value = (value * 9000 + 9000) / 100;

            List<AStatFunction> stats = new List<AStatFunction>();
            stats.Add(new StatSetFunction(stat, 0));
            stats.Add(new StatSetFunction(stat, value, true));

            admin.PlayerStats.AddStat(admin, stats);
            admin.PlayerStats.UpdateStatInfo();

            if(stat == StatType.MaxHp || stat == StatType.MaxMp || stat == StatType.MaxFp) admin.PlayerStats.SynchronizeLifeWithMaxStats();
        }
    }
}
