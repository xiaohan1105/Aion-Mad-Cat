using GameWorldServer.Model.Stats.Enums;

namespace GameWorldServer.Model.Stats.Functions.Enchantment
{
    public class EnchantmentPercentFunction : AEnchantmentFunction
    {
        #region Properties
        public override FunctionType Priority => FunctionType.Percent;
        #endregion
        public EnchantmentPercentFunction(EnchantmentStatType statName, int value, bool isBonuse = false) : base(statName, value, isBonuse, false)
        {

        }

        public override void ApplyFunction(ref CreatureStat stat)
        {
            if (IsBonuse) stat.Bonus = (int)(stat.Bonus + stat.Base * (Value * StatName.GetSign() / 100f));
            else stat.Base = (int)(stat.Base * (1 + Value * StatName.GetSign() / 100f));
        }
    }
}
