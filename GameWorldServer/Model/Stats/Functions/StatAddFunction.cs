using GameWorldServer.Model.Stats.Enums;

namespace GameWorldServer.Model.Stats.Functions
{
    public class StatAddFunction : AStatFunction
    {
        #region Properties
        public override FunctionType Priority => m_bonus ? FunctionType.Bonus : FunctionType.Base;
        #endregion
        public StatAddFunction(StatType statName, int value, bool isBonuse = false) : base(statName, value, isBonuse)
        {
        }

        public override void ApplyFunction(ref CreatureStat stat)
        {
            if (IsBonuse) stat.Bonus += (Value * StatName.GetSign());
            else stat.Base += (Value * StatName.GetSign());
        }
    }
}
