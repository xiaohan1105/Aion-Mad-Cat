using GameWorldServer.Model.Stats.Enums;

namespace GameWorldServer.Model.Stats.Functions
{
    public class StatSetFunction : AStatFunction
    {
        #region Properties
        public override FunctionType Priority => FunctionType.Set;
        #endregion
        public StatSetFunction(StatType statName, int value, bool bonus = false) : base(statName, value, bonus)
        {
        }

        public override void ApplyFunction(ref CreatureStat stat)
        {
            if (IsBonuse) stat.Bonus = Value;
            else stat.Base = Value;
        }
    }
}
