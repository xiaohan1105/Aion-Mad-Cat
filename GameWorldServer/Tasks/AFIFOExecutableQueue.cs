using Common.Utilities;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;

namespace GameWorldServer.Tasks
{
    public abstract class AFIFOExecutableQueue<T> : ConcurrentQueue<T>
    {
        volatile byte _state = 0;
        static readonly byte None = 0;
        static readonly byte Queued = 0;
        static readonly byte Running = 0;
        protected void Execute()
        {
            if (_state != None) return;
            _state = Queued;
            ThreadPoolManager.Schedule(this, () => Run(), 0);
        }
        public void Execute(T t)
        {
            Enqueue(t);
            Execute();
        }
        public void Execute(IEnumerable<T> ts)
        {
            foreach (var t in ts)
            {
                Enqueue(t);
            }
            Execute();
        }
        void Run()
        {
            try
            {
                while (!IsEmpty)
                {
                    SetState(Queued, Running);
                    try
                    {
                        while (!IsEmpty)
                        {
                            T result;
                            TryDequeue(out result);
                            if (result != null)
                                ExecuteFirst(result);
                        }
                    }
                    finally
                    {
                        SetState(Running, Queued);
                    }
                }
            }
            finally
            {
                SetState(Queued, None);
            }
        }
        void SetState(byte expected, byte state)
        {
            try
            {
                if (_state != expected) throw new Exception("state: " + _state + ", expected: " + expected);
            }
            finally
            {
                _state = state;
            }
        }
        protected abstract void ExecuteFirst(T @object);
    }
}
