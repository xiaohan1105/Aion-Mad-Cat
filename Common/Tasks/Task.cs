using Common.Utilities;
using System;

namespace Common.Tasks
{
    public abstract class Task
    {
        #region Variables
        protected int m_dueTime;
        protected int m_period;
        protected bool m_completed;
        protected bool m_isSlowTask;
        protected bool m_isCronTask;

        bool m_activate = false;
        string m_name;

        internal DateTime TaskBeginTime;

        public DateTime NextUpdateTime = DateTime.Now;
        #endregion
        #region Properties
        public bool IsSlowTask { get => m_isSlowTask; set => m_isSlowTask = value; }
        public bool IsCronTask { get => m_isCronTask; set => m_isCronTask = value; }
        public string Name { get => m_name; set => m_name = value; }
        public bool Completed => m_completed;
        #endregion
        public Task(int dueTime, int period, string name)
        {
            if (period < 0)
                Log.Debug("period < 0");
            m_dueTime = dueTime;
            m_period = period;
            m_name = name;
        }

        public abstract void CallBack();

        protected virtual void OnActivate()
        {
        }

        public bool Activated => m_activate;

        public int DueTime { get => m_dueTime; set => m_dueTime = value; }

        public int Period { get => m_period; set => m_period = value; }

        public void Activate()
        {
            NextUpdateTime = DateTime.Now.AddMilliseconds(m_dueTime);
            TaskManager.Instance.RegisterTask(this);
            m_activate = true;
            OnActivate();
        }

        public void Deactivate()
        {
            TaskManager.Instance.RemoveTask(this);
            if (m_activate)
            {
                m_activate = false;
                OnDeactivate();
            }
        }

        protected virtual void OnDeactivate()
        {
            m_completed = true;
        }

        public override string ToString()
        {
            return m_name != null ? m_name : base.ToString();
        }

    }
}
