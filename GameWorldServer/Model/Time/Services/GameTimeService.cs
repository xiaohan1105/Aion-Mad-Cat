using Common.Startup;
using Common.Startup.Attributes;
using Common.Startup.Enums;
using Common.Tasks;
using Common.Utilities;
using Common.Utilities.Patterns;
using GameWorldServer.Config.Model;
using GameWorldServer.Model.Time.Enums;
using GameWorldServer.Model.World.Services;
using System;

namespace GameWorldServer.Model.Time.Services
{
    [Startup(StartupType.Data)]
    public class GameTimeService : Singleton<GameTimeService>, IStartup
    {
        #region Variables
        readonly static int sm_gameTimeUpdate = 3 * 60000;
        readonly static object sm_timeLock = new object();

        protected GameTime m_time;
        protected bool m_startedClock = false;
        protected SimpleTask m_timeTask;
        protected SimpleTask m_timeUpdateTask;
        #endregion
        #region Properties
        public DayTime DayTime => m_time.DayTime;
        public int Time => m_time.Time;
        public short Year => m_time.Year;
        public sbyte Month => m_time.Month;
        public sbyte Day => m_time.Day;
        public sbyte Hour => m_time.Hour;
        public sbyte Minute => m_time.Minute;
        #endregion
        public void Initialize()
        {
            m_time = new GameTime(GameConfig.Instance.GameTime);
            m_timeTask = ThreadPoolManager.Schedule($"Game time task", () => { lock (sm_timeLock) { m_time.Increase(); } }, 0, 5000, false);
            m_timeUpdateTask = ThreadPoolManager.Schedule($"Game time update task", () => GameTimeUpdateTask(), sm_gameTimeUpdate, sm_gameTimeUpdate);
            StartClock();
        }
        public void StartClock()
        {
            if (m_startedClock)
                throw new InvalidOperationException("[GameTimeService] Clock is already started");

            m_timeTask?.Activate();

            m_startedClock = true;
        }

        public void ReloadTime(int time)
        {
            lock (sm_timeLock)
            {
                m_time = new GameTime(time);

                m_time.CheckDayTimeChange();

                WorldService.Instance.DoAllPlayer(p => p.PlayerController.OnUpdateGameTime());
                GameConfig.Instance.GameTime = m_time.Time;
                GameConfig.Instance.SaveConfig();
            }
        }

        void GameTimeUpdateTask()
        {
            lock (sm_timeLock)
            {
                WorldService.Instance.DoAllPlayer(p => p.PlayerController.OnUpdateGameTime());
                GameConfig.Instance.GameTime = m_time.Time;
                GameConfig.Instance.SaveConfig();
            }
        }
    }
}
