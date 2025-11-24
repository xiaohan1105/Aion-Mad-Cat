using GameWorldServer.Model.Stats.Enums;

namespace GameWorldServer.Model.Stats.Functions
{
    public class StatPercentFunction : AStatFunction
    {
        #region Properties
        public override FunctionType Priority => FunctionType.Percent;
        #endregion
        public StatPercentFunction(StatType statName, int value, bool isBonuse = false) : base(statName, value, isBonuse, true)
        {
        }

        public override void ApplyFunction(ref CreatureStat stat)
        {
            if (IsBonuse) stat.Bonus = (int)(stat.Bonus + stat.Base * (Value * StatName.GetSign() / 100f));
            else stat.Base = (int)(stat.Base * (1 + Value * StatName.GetSign() / 100f));
        }
    }
}
