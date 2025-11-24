using Common.Utilities;
using Common.Utilities.Patterns;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;

namespace Common.Tasks
{
    public class TaskManager : Singleton<TaskManager>
    {
        HashSet<Task> registered = new HashSet<Task>();
        ConcurrentQueue<Task> fifo = new ConcurrentQueue<Task>();
        ConcurrentQueue<Task> slowFifo = new ConcurrentQueue<Task>();
        ConcurrentQueue<Task> cronFifo = new ConcurrentQueue<Task>();
        AutoResetEvent waiter = new AutoResetEvent(false);
        AutoResetEvent waiterSlow = new AutoResetEvent(false);
        AutoResetEvent waiterCron = new AutoResetEvent(false);
        List<Thread> threadpool = new List<Thread>();
        int exeCount;
        int exeTime;
        DateTime exeStamp = DateTime.Now, schedulerStamp = DateTime.Now;
        int schedulerTime;
        int schedulerCount;
        Stopwatch watch = new Stopwatch();
        Task[] tasks = new Task[0];

        public int AverageScheduleTime { get; set; }
        public int AverageExecutionTime { get; set; }
        public int RegisteredCount { get { return registered.Count; } }

        public Dictionary<string, int> TenTasksWithMostInstances
        {
            get
            {
                Dictionary<string, int> tmp = new Dictionary<string, int>();
                Task[] tasks;
                lock (registered)
                {
                    tasks = new Task[registered.Count];
                    registered.CopyTo(tasks);
                }
                foreach (Task task in tasks)
                {
                    if (!tmp.ContainsKey(task.Name))
                    {
                        tmp[task.Name] = 1;
                    }
                    else
                        tmp[task.Name]++;
                }
                Dictionary<string, int> res = new Dictionary<string, int>();
                foreach (KeyValuePair<string, int> i in (from t in tmp orderby t.Value descending select t).Take(10))
                {
                    res[i.Key] = i.Value;
                }
                return res;
            }
        }

        public List<string> GetTaskNames()
        {
            List<string> names = new List<string>();
            Task[] tasks;
            lock (registered)
            {
                tasks = new Task[registered.Count];
                registered.CopyTo(tasks);
            }
            foreach (Task task in tasks)
            {
                names.Add(task.Name);
            }
            return names;
        }

        public int ExecutionCountPerMinute { get; set; }
        Thread main;
        public TaskManager()
        {
            SetWorkerCount(2, 4, 1);
            Start();
        }

        public void SetWorkerCount(int count, int slowCount, int cronCount)
        {
            foreach (Thread i in threadpool)
            {
                ClientManager.RemoveThread(i.Name);
                i.Abort();
            }
            threadpool.Clear();
            for (int i = 0; i < count; i++)
            {
                Thread thread = new Thread(Worker);
                thread.Priority = ThreadPriority.Highest;
                thread.Name = string.Format("Worker({0})", thread.ManagedThreadId);
                ClientManager.AddThread(thread);
                thread.Start();
                threadpool.Add(thread);
            }
            for (int i = 0; i < slowCount; i++)
            {
                Thread thread = new Thread(WorkerSlow);
                thread.Name = string.Format("WorkerSlow({0})", thread.ManagedThreadId);
                ClientManager.AddThread(thread);
                thread.Start();
                threadpool.Add(thread);
            }

            for (int i = 0; i < cronCount; i++)
            {
                Thread thread = new Thread(WorkerCron);
                thread.Priority = ThreadPriority.BelowNormal;
                thread.Name = string.Format("WorkerCron({0})", thread.ManagedThreadId);
                ClientManager.AddThread(thread);
                thread.Start();
                threadpool.Add(thread);
            }
        }

        public void Start()
        {
            if (main != null)
            {
                ClientManager.RemoveThread(main.Name);
                main.Abort();
            }
            main = new Thread(MainLoop);
            main.Name = string.Format("ThreadPoolMainLoop({0})", main.ManagedThreadId);
            ClientManager.AddThread(main);
            main.Start();
        }

        public void Stop()
        {
            foreach (Thread i in threadpool)
            {
                ClientManager.RemoveThread(i.Name);
                i.Abort();
            }
            threadpool.Clear();
            if (main != null)
            {
                ClientManager.RemoveThread(main.Name);
                main.Abort();
            }
        }

        public void RegisterTask(Task task)
        {
            lock (registered)
                registered.Add(task);
        }

        public void RemoveTask(Task task)
        {
            lock (registered)
                registered.Remove(task);
        }

        void PushTaskes()
        {
            DateTime now = DateTime.Now;
            if ((now - exeStamp).TotalMinutes > 1)
            {
                AverageExecutionTime = exeCount > 0 ? exeTime / exeCount : 0;
                ExecutionCountPerMinute = exeCount;
                Interlocked.Exchange(ref exeCount, 0);
                Interlocked.Exchange(ref exeTime, 0);
                exeStamp = now;
            }
            if ((now - schedulerStamp).TotalMinutes > 1)
            {
                AverageScheduleTime = schedulerCount > 0 ? schedulerTime / schedulerCount : 0;
                Interlocked.Exchange(ref schedulerCount, 0);
                Interlocked.Exchange(ref schedulerTime, 0);
                schedulerStamp = now;
            }
            Interlocked.Increment(ref schedulerCount);
            watch.Restart();
            int length;
            lock (registered)
            {
                int count = registered.Count;
                if (tasks.Length < count)
                    tasks = new Task[count];
                length = count;
                registered.CopyTo(tasks);
            }
            for (int i = 0; i < length; i++)
            {
                Task task = tasks[i];
                try
                {
                    if (now > task.NextUpdateTime)
                    {
                        task.NextUpdateTime = now.AddMilliseconds(task.Period);
                        task.TaskBeginTime = now;
                        if (task.IsSlowTask)
                        {
                            slowFifo.Enqueue(task);
                            waiterSlow.Set();
                        }
                        else if (task.IsCronTask)
                        {
                            task.NextUpdateTime = now.AddMilliseconds((60 - now.Second) * 1000);
                            cronFifo.Enqueue(task);
                            waiterCron.Set();
                        }
                        else
                        {
                            fifo.Enqueue(task);
                            waiter.Set();
                        }
                    }
                }
                catch (Exception ex)
                {
                    Log.Error(ex);
                }
            }
            watch.Stop();
            Interlocked.Add(ref schedulerTime, (int)watch.ElapsedMilliseconds);
        }

        private void MainLoop()
        {
            try
            {
                while (true)
                {
                    PushTaskes();
                    if (registered.Count > 1000)
                    {
                        int waitTime = 10000 / registered.Count;
                        if (waitTime > 10)
                            waitTime = 10;
                        if (waitTime == 0)
                            waitTime = 1;
                        Thread.Sleep(waitTime);
                    }
                    else
                        Thread.Sleep(1);
                }
            }
            catch (ThreadAbortException)
            {
                ClientManager.RemoveThread(Thread.CurrentThread.Name);
            }
            catch (Exception ex)
            {
                Log.Error(ex);
            }
            ClientManager.RemoveThread(Thread.CurrentThread.Name);
        }

        void Worker()
        {
            WorkerIntern(fifo, waiter);
        }

        void WorkerSlow()
        {
            WorkerIntern(slowFifo, waiterSlow);
        }
        void WorkerCron()
        {
            WorkerIntern(cronFifo, waiterCron);
        }

        private void WorkerIntern(ConcurrentQueue<Task> fifo, AutoResetEvent waiter)
        {
            try
            {
                while (true)
                {
                    Task task;
                    while (fifo.TryDequeue(out task))
                    {
                        try
                        {
                            task.CallBack();
                            Interlocked.Add(ref exeTime, (int)(DateTime.Now - task.TaskBeginTime).TotalMilliseconds);
                            Interlocked.Increment(ref exeCount);
                        }
                        catch (Exception ex)
                        {
                            Log.Error(ex);
                        }
                    }
                    waiter.WaitOne(5);
                }
            }
            catch (ThreadAbortException)
            {
                ClientManager.RemoveThread(Thread.CurrentThread.Name);
            }
            catch (Exception ex)
            {
                Log.Error("Critical ERROR! Worker terminated unexpected!");
                Log.Error(ex);
            }
            ClientManager.RemoveThread(Thread.CurrentThread.Name);
        }
    }
}
