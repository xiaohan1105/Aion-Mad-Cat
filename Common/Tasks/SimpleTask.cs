using System;

namespace Common.Tasks
{
    public class SimpleTask : Task
    {
        Action<SimpleTask> m_callback;
        bool m_shouldDeactivate;
        public SimpleTask(string name, int dueTime, Action<SimpleTask> callback) : base(dueTime, dueTime, name)
        {
            m_callback = callback;
            m_shouldDeactivate = true;
        }

        public SimpleTask(string name, int dueTime, int period, Action<SimpleTask> callback) : base(dueTime, period, name)
        {
            m_callback = callback;
        }

        public override void CallBack()
        {
            if (m_shouldDeactivate) Deactivate();
            m_callback(this);
        }

        public override bool Equals(object obj)
        {
            return obj is SimpleTask task &&
                   Name == task.Name;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Name);
        }
    }
}
