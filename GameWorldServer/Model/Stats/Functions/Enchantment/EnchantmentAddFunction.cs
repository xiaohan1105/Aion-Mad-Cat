using GameWorldServer.Model.Stats.Enums;

namespace GameWorldServer.Model.Stats.Functions.Enchantment
{
    public class EnchantmentAddFunction : AEnchantmentFunction
    {
        #region Properties
        public override FunctionType Priority => m_bonus ? FunctionType.Bonus : FunctionType.Base;
        #endregion
        public EnchantmentAddFunction(EnchantmentStatType statName, int value, bool isBonuse = false, bool random = false) : base(statName, value, isBonuse, random)
        {
            
        }

        public override void ApplyFunction(ref CreatureStat stat)
        {
            if (IsBonuse) stat.Bonus += (Value * StatName.GetSign());
            else stat.Base += (Value * StatName.GetSign());
        }
    }
}
