using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Stats;
using GameWorldServer.Model.Stats.Functions.Enchantment;
using System.Collections.Generic;

namespace GameWorldServer.Model.AionObject.Items
{
    public class EnchantmentBonus : IStatOwner
    {
        #region Variables
        protected List<AEnchantmentFunction> m_statFunctions;
        #endregion
        #region Properties
        public IEnumerable<AEnchantmentFunction> StatFunctions => m_statFunctions;
        #endregion
        public EnchantmentBonus(IEnumerable<AEnchantmentFunction> statFunctions)
        {
            m_statFunctions = new List<AEnchantmentFunction>(statFunctions);
        }
        public void ApplyBonus(ref PlayerObject player)
        {
            player.CreatureStats.AddStat(this, m_statFunctions);
        }
        public void UnapplyBonus(ref PlayerObject player)
        {
            player.CreatureStats.RemoveStat(this);
        }
    }
}
