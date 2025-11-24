using GameWorldServer.Model.Stats.Conditions;
using GameWorldServer.Model.Stats.Enums;
using System.Collections.Generic;

namespace GameWorldServer.Model.Stats.Functions
{
    public abstract class AStatFunction
    {
        #region Variables
        protected StatType m_name;
        protected bool m_bonus;
        protected bool m_percent;
        protected int m_value;
        protected List<IStatCondition> m_conditions;
        #endregion
        #region Properties
        public StatType StatName => m_name;
        public bool IsBonuse => m_bonus;
        public bool IsPercent => m_percent;
        public int Value => m_value;
        public abstract FunctionType Priority { get; }
        #endregion
        protected AStatFunction(StatType statName, int value, bool isBonuse = false, bool isPercent = false)
        {
            m_name = statName;
            m_value = value;
            m_bonus = isBonuse;
            m_percent = isPercent;
            m_conditions = new List<IStatCondition>();
        }
        public AStatFunction WithCondition(IStatCondition condition)
        {
            if(condition != null)
                m_conditions.Add(condition);
            return this;
        }
        public abstract void ApplyFunction(ref CreatureStat stat);
        public virtual bool Validate(CreatureStat stat)
        {
            foreach (var condition in m_conditions)
            {
                if (!condition.Validate(stat, this)) return false;
            }
            return true;
        }

        public override bool Equals(object obj)
        {
            return base.Equals(obj);
        }

        public override int GetHashCode()
        {
            return base.GetHashCode();
        }

        public override string ToString()
        {
            return $"{StatName} {Value} {IsBonuse} {IsPercent}";
        }
    }
}
