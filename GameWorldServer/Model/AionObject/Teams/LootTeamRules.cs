using GameWorldServer.Model.AionObject.Teams.Enums;

namespace GameWorldServer.Model.AionObject.Teams
{
    public class LootTeamRules
    {
        #region Variables
        protected LootRuleType m_ruleType;
        protected LootDistribution m_distribution;
        #endregion
        #region Properties
        public LootRuleType RuleType => m_ruleType;
        public LootDistribution Distribution => m_distribution;
        #endregion
        public LootTeamRules()
        {
            m_ruleType = LootRuleType.RoundRobin;
            m_distribution = LootDistribution.RollDice;
        }
    }
}
