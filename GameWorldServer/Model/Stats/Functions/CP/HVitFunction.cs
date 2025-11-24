using Common.Utilities;
using GameWorldServer.Data;
using GameWorldServer.Model.Stats.Enums;
using GameWorldServer.Model.Stats.Templates;

namespace GameWorldServer.Model.Stats.Functions.CP
{
    public class HVitFunction : AStatFunction
    {
        static HighdevaFirstStatTemplate sm_template;
        static HighdevaFirstStatTemplate Template
        {
            get
            {
                if (sm_template == null) sm_template = DataManager.Instance.HighdevaFirstStatTemplates[Utility.Normalize(StatType.HVit.ToString())];
                return sm_template;
            }
        }
        #region Properties
        public override FunctionType Priority => FunctionType.Bonus;
        #endregion
        public HVitFunction(int value) : base(StatType.HVit, value, true)
        {
        }

        public override void ApplyFunction(ref CreatureStat stat)
        {
            if (stat.StatName == StatType.HVit)
            {
                stat.Bonus += m_value;
                return;
            }
            stat.Bonus += Template.GetStatValue(stat.StatName, stat.Owner.CreatureStats.GetStat(StatType.HVit).Bonus, m_value);
        }
    }
}
