using Common.Utilities;
using GameWorldServer.Data;
using GameWorldServer.Model.Stats.Enums;
using GameWorldServer.Model.Stats.Templates;

namespace GameWorldServer.Model.Stats.Functions.CP
{
    public class HKnoFunction : AStatFunction
    {
        static HighdevaFirstStatTemplate sm_template;
        static HighdevaFirstStatTemplate Template
        {
            get
            {
                if (sm_template == null) sm_template = DataManager.Instance.HighdevaFirstStatTemplates[Utility.Normalize(StatType.HKno.ToString())];
                return sm_template;
            }
        }
        #region Properties
        public override FunctionType Priority => FunctionType.Bonus;
        #endregion
        public HKnoFunction(int value) : base(StatType.HKno, value, true)
        {
        }

        public override void ApplyFunction(ref CreatureStat stat)
        {
            if (stat.StatName == StatType.HKno)
            {
                stat.Bonus += m_value;
                return;
            }
            stat.Bonus += Template.GetStatValue(stat.StatName, stat.Owner.CreatureStats.GetStat(StatType.HKno).Bonus, m_value);
        }
    }
}
