using Common.Utilities;
using GameWorldServer.Data;
using GameWorldServer.Model.Stats.Enums;
using GameWorldServer.Model.Stats.Templates;

namespace GameWorldServer.Model.Stats.Functions.CP
{
    public class HStrFunction : AStatFunction
    {
        static HighdevaFirstStatTemplate sm_template;
        static HighdevaFirstStatTemplate Template
        { 
            get
            {
                if (sm_template == null) sm_template = DataManager.Instance.HighdevaFirstStatTemplates[Utility.Normalize(StatType.HStr.ToString())];
                return sm_template;
            } 
        }
        #region Properties
        public override FunctionType Priority => FunctionType.Bonus;
        #endregion
        public HStrFunction(int value) : base(StatType.HStr, value, true)
        {
        }

        public override void ApplyFunction(ref CreatureStat stat)
        {
            if (stat.StatName == StatType.HStr)
            {
                stat.Bonus += m_value;
                return;
            }
            stat.Bonus += Template.GetStatValue(stat.StatName, stat.Owner.CreatureStats.GetStat(StatType.HStr).Bonus, m_value);
        }
    }
}
