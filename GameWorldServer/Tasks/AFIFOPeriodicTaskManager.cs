using Common.Utilities;
using System;
using System.Collections.Concurrent;

namespace GameWorldServer.Tasks
{
    public abstract class AFIFOPeriodicTaskManager<T> : APeriodicTaskManager
    {
        static readonly object _readlock = new object();
        static readonly object _writelock = new object();

        ConcurrentQueue<T> _queue = new ConcurrentQueue<T>();
        ConcurrentQueue<T> _activeTasks = new ConcurrentQueue<T>();
        protected AFIFOPeriodicTaskManager(int periodTime) : base(periodTime)
        {
        }
        public void Add(T t)
        {
            lock (_writelock)
            {
                _queue.Enqueue(t);
            }
        }

        public override void Run()
        {
            lock (_readlock)
            {
                _activeTasks = new ConcurrentQueue<T>(_queue);
                _queue.Clear();
            }
            T t;
            while (_activeTasks.TryDequeue(out t))
            {
                try
                {
                    CallTask(t);
                }
                catch (Exception e)
                {
                    Log.Warn(e.ToString());
                }
                finally
                {
                    if (CalledMethod != string.Empty)
                        typeof(T).GetMethod(CalledMethod)?.Invoke(t, null);
                }
            }
        }
        protected abstract void CallTask(T t);
        protected virtual string CalledMethod { get; } = string.Empty;
    }
}
