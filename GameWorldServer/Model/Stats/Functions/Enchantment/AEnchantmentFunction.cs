using GameWorldServer.Model.Stats.Enums;

namespace GameWorldServer.Model.Stats.Functions.Enchantment
{
    public abstract class AEnchantmentFunction : AStatFunction
    {
        #region Variables
        protected EnchantmentStatType m_enchantmentName;
        protected bool m_random;
        #endregion
        #region Properties
        public EnchantmentStatType EnchantmentStatType => m_enchantmentName;
        public bool Random => m_random;
        #endregion
        public AEnchantmentFunction(EnchantmentStatType statName, int value, bool isBonuse, bool random) : base(statName.GetStatType(), value, isBonuse)
        {
            m_enchantmentName = statName;
            m_random = random;
        }
    }
}
