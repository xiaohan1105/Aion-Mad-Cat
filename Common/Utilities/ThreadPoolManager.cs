using Common.Tasks;
using Common.Tasks.Cron;
using System;

namespace Common.Utilities
{
    public class ThreadPoolManager
    {
        public static SimpleTask Schedule(object uniqueName, Action action, int delay, int period = 0, bool activation = true)
        {
            return Schedule(uniqueName.ToString(), action, delay, period, activation);
        }
        public static SimpleTask Schedule(string uniqueName, Action action, int delay, int period = 0, bool activation = true)
        {
            SimpleTask task;
            if (period > 0) task = new SimpleTask(uniqueName, delay, period, (t) => action?.Invoke());
            else task = new SimpleTask(uniqueName, delay, (t) => action?.Invoke());

            if (activation) task.Activate();

            return task;
        }
        public static SimpleTask ScheduleLong(object uniqueName, Action action, int delay, int period = 0, bool activation = true)
        {
            return ScheduleLong(uniqueName.ToString(), action, delay, period, activation);
        }
        public static SimpleTask ScheduleLong(string uniqueName, Action action, int delay, int period = 0, bool activation = true)
        {
            SimpleTask task;
            if (period > 0) task = new SimpleTask(uniqueName, delay, period, (t) => action?.Invoke());
            else task = new SimpleTask(uniqueName, delay, (t) => action?.Invoke());

            task.IsSlowTask = true;

            if (activation) task.Activate();

            return task;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="uniqueName"></param>
        /// <param name="action">Action</param>
        /// <param name="cron">Default: * * * * * => * -> min(0 - 59) | * -> hour(0 - 23) | * -> day of month(1 - 31) | * -> month(1 - 12) | * -> day of week(0 - 6) (Sunday = 0)</param>
        /// <returns></returns>
        public static CronTask ScheduleCron(string uniqueName, Action action, string cron)
        {
            CronTask task = new CronTask(uniqueName, cron, (t) => action?.Invoke());

            task.Activate();

            return task;
        }
    }
}
