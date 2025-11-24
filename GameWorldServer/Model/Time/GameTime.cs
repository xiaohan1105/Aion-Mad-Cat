using GameWorldServer.Model.Time.Enums;
using GameWorldServer.Model.World.Services;
using System;

namespace GameWorldServer.Model.Time
{
    public class GameTime
    {
        #region Variables
        private static readonly int sm_minutesInHour = 60;
        private static readonly int sm_minutesInDay = sm_minutesInHour * 24;
        private static readonly int sm_minutesInYear = (31 * 7 + 30 * 4 + 28) * sm_minutesInDay;

        protected int m_gameTime;
        protected DayTime m_dayTime;

        protected short m_oldHour, m_oldDay, m_oldMonth;
        #endregion
        #region Properties
        public DayTime DayTime => m_dayTime;
        public int Time => m_gameTime;
        public short Year => (short)(m_gameTime / sm_minutesInYear);
        public sbyte Month 
        {
            get
            {
                sbyte result = 1;
                int minutesInYear = m_gameTime % sm_minutesInYear;
                int days;
                foreach (var month in Enum.GetValues(typeof(Monthes)))
                {
                    days = ((Monthes)month).GetDays();
                    if ((minutesInYear - days * sm_minutesInDay) > 0)
                    {
                        minutesInYear -= (days * sm_minutesInDay);
                        result++;
                    }                        
                    else if ((minutesInYear - days * sm_minutesInDay) == 0)
                        return ++result;
                    else
                        return result;
                }
                return result;
            }
        }
        public sbyte Day 
        { 
            get
            {
                int minutesInYear = m_gameTime % sm_minutesInYear;
                int days;
                foreach (var month in Enum.GetValues(typeof(Monthes)))
                {
                    days = ((Monthes)month).GetDays();
                    if ((minutesInYear - days * sm_minutesInDay) > 0)
                        minutesInYear -= (days * sm_minutesInDay);
                    else if ((minutesInYear - days * sm_minutesInDay) == 0)
                        break;
                    else
                        return (sbyte)(minutesInYear / sm_minutesInDay + 1);
                }
                return 1;
            } 
        }
        public sbyte Hour => (sbyte)((m_gameTime % sm_minutesInDay) / sm_minutesInHour);
        public sbyte Minute => (sbyte)(m_gameTime % sm_minutesInHour);
        #endregion
        public GameTime(int gameTime)
        {
            if (gameTime < 0) throw new InvalidOperationException("Time must be >= 0");
            m_gameTime = gameTime;
            UpdateDayTime();
        }

        public void UpdateDayTime()
        {
            sbyte hour = Hour;
            if (hour > 21 || hour < 4)
                m_dayTime = DayTime.Night;
            else if (hour > 16)
                m_dayTime = DayTime.Evening;
            else if (hour > 8)
                m_dayTime = DayTime.Afternoon;
            else
                m_dayTime = DayTime.Morning;
        }
        public void Increase()
        {
            m_oldHour = Hour;
            m_oldDay = Day;
            m_oldMonth = Month;

            m_gameTime++;

            if (Minute == 0)
                CheckDayTimeChange();
        }

        public void CheckDayTimeChange()
        {
            var old = m_dayTime;
            UpdateDayTime();

            if (m_oldHour != Hour)
                OnHourChange();
            if (m_oldDay != Day)
                OnDayChange();
            if (m_oldMonth != Month)
                OnMonthChange();

            if (old != m_dayTime)
                OnDayTimeChange();
        }

        private void OnHourChange()
        {
            SpawnService.Instance.CheckHourConditions();
            //TODO Zone fly
        }
        private void OnDayChange()
        {
            SpawnService.Instance.CheckDayConditions();
            //TODO Zone fly
        }
        private void OnMonthChange()
        {
            SpawnService.Instance.CheckMonthConditions();
            //TODO Zone fly
        }

        private void OnDayTimeChange()
        {
            //TODO Weather
        }
    }
}
