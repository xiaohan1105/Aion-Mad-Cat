using AiCore.Enums;
using System.Collections.Concurrent;

namespace AiCore
{
    public class AiController
    {
        #region Variables
        protected ConcurrentQueue<AiAction> m_actions;
        protected AiAction m_actualAction;
        #endregion
        public AiAction Action => m_actualAction;
        public AiController()
        {
            m_actions = new ConcurrentQueue<AiAction>();
        }
        public void AddAction(AiAction action)
        {
            m_actions.Enqueue(action);
        }
        public void SetActualAction(AiAction action)
        {
            m_actualAction?.DoBreakAction();

            m_actualAction = action;
            m_actualAction.DoAction();
        }
        public void ClearActions()
        {
            m_actions.Clear();
        }
        public void DoNextAction()
        {
            if (m_actualAction != null)
            {
                if (m_actualAction.Status == AiActionStatus.Running) return;
                if (m_actualAction.Status == AiActionStatus.Success || m_actualAction.Status == AiActionStatus.Failed) m_actualAction = null;
            }

            if (m_actions.TryDequeue(out m_actualAction))
            {
                m_actualAction.DoAction();
            }
        }
    }
}
