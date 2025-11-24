using Common.Utilities;
using GameWorldServer.Data;
using GameWorldServer.Model.Stats.Enums;
using GameWorldServer.Model.Stats.Templates;

namespace GameWorldServer.Model.Stats.Functions.CP
{
    public class HAgiFunction : AStatFunction
    {
        static HighdevaFirstStatTemplate sm_template;
        static HighdevaFirstStatTemplate Template
        {
            get
            {
                if (sm_template == null) sm_template = DataManager.Instance.HighdevaFirstStatTemplates[Utility.Normalize(StatType.HAgi.ToString())];
                return sm_template;
            }
        }
        #region Properties
        public override FunctionType Priority => FunctionType.Bonus;
        #endregion
        public HAgiFunction(int value) : base(StatType.HAgi, value, true)
        {
        }

        public override void ApplyFunction(ref CreatureStat stat)
        {
            if (stat.StatName == StatType.HAgi)
            {
                stat.Bonus += m_value;
                return;
            }
            stat.Bonus += Template.GetStatValue(stat.StatName, stat.Owner.CreatureStats.GetStat(StatType.HAgi).Bonus, m_value);
        }
    }
}
