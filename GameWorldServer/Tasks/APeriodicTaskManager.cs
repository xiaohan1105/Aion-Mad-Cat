using Common.Utilities;

namespace GameWorldServer.Tasks
{
    public abstract class APeriodicTaskManager : StartupHook
    {
        readonly int m_periodTime;

        protected APeriodicTaskManager(int periodTime)
        {
            m_periodTime = periodTime;
            StartupManager.Instance.AddStartUp(this);
            Log.Debug("[PeriodicTaskManager] " + GetType().Name + ": Initialized.");
        }

        public void OnStartup()
        {
            ThreadPoolManager.ScheduleLong(GetType().Name, () => Run(), 1000, m_periodTime);
        }
        public abstract void Run();
    }
}
