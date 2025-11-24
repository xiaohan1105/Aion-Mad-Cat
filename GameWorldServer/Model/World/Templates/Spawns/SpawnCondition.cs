using Common.Models.Maths;
using GameWorldServer.Model.Time.Services;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace GameWorldServer.Model.World.Templates.Spawns
{
    public class SpawnCondition
    {
        /// <summary>
        /// Game time
        /// </summary>
        [XmlElement("start_time")]
        public sbyte StartTime = -1;
        [XmlElement("start_day")]
        public sbyte StartDay = -1;
        [XmlElement("start_month")]
        public sbyte StartMonth = -1;
        /// <summary>
        /// Game time
        /// </summary>
        [XmlElement("end_time")]
        public sbyte EndTime = -1;
        [XmlElement("end_day")]
        public sbyte EndDay = -1;
        [XmlElement("end_month")]
        public sbyte EndMonth = -1;
        [XmlElement("extcondition")]
        public string ExtCondition;
        protected ParenthesesExVar m_extcondition;
        public IEnumerable<string> VariableNames => m_extcondition?.VariableNames ?? new List<string>();
        public void PostDeserialize()
        {
            if (!string.IsNullOrEmpty(ExtCondition))
            {
                m_extcondition = new ParenthesesExVar(ExtCondition);
            }

        }
        public bool Validation(Dictionary<string, int> variables)
        {
            return m_extcondition?.Valide(variables) ?? true && InTime();
        }
        bool InTime()
        {
            sbyte month = GameTimeService.Instance.Month;
            sbyte day = GameTimeService.Instance.Day;
            sbyte hour = GameTimeService.Instance.Hour;
            if (StartMonth != -1 && !CheckDate(month, StartMonth, EndMonth))
            {
                return false;
            }
            if (StartDay != -1 && !CheckDate(day, StartDay, EndDay))
            {
                return false;
            }
            if (StartTime != -1 && !CheckHour(hour, StartTime, EndTime))
            {
                return false;
            }
            return true;
        }
        bool CheckDate(sbyte currentDate, sbyte startDate, sbyte endDate)
        {
            if (startDate < endDate)
            {
                if (!(currentDate >= startDate && currentDate <= endDate))
                {
                    return false;
                }
            }
            else if (startDate > endDate)
            {
                if (!(currentDate >= startDate || currentDate <= endDate))
                {
                    return false;
                }
            }
            return true;
        }
        bool CheckHour(sbyte currentTime, sbyte startTime, sbyte endTime)
        {
            if (startTime < endTime)
            {
                if (!(currentTime >= startTime && currentTime < endTime))
                {
                    return false;
                }
            }
            else if (startTime > endTime)
            {
                if (!(currentTime >= startTime || currentTime < endTime))
                {
                    return false;
                }
            }
            return true;
        }
    }
    public class SpawnConditionValue
    {
        public SpawnCondition SpawnCondition;
        public TerritorySpawn TerritorySpawn;
        public string Name;
        public int Value;

        public SpawnConditionValue(SpawnCondition spawnCondition, TerritorySpawn territorySpawn, string name, int value)
        {
            SpawnCondition = spawnCondition;
            TerritorySpawn = territorySpawn;
            Name = name;
            Value = value;
        }
    }
}
