using System;

namespace Common.Tasks.Cron
{
    public class CronTask : Task
    {
        Action<CronTask> m_callback;
        readonly CronSchedule m_cronSchedule;
        public CronTask(string name, string cron, Action<CronTask> callback) : base(0, 1000, name)
        {
            m_isCronTask = true;
            m_callback = callback;
            m_cronSchedule = new CronSchedule(cron);
        }

        public override void CallBack()
        {
            if (m_cronSchedule?.isTime(DateTime.Now) ?? false)
            {
                m_callback(this);
            }
        }

        public override bool Equals(object obj)
        {
            return obj is CronTask task &&
                   Name == task.Name;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Name);
        }
    }
}
