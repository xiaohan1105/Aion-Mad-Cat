using AiCore.Enums;
using System;

namespace AiCore
{

    public class AiAction
    {
        #region Variables
        protected Action<AiAction> m_action;
        protected Action<AiAction> m_break;
        protected AiActionStatus m_status;
        protected bool m_multi;
        #endregion
        #region Properties
        public AiActionStatus Status { get => m_status; set => m_status = value; }
        public Action<AiAction> BreakAction { set => m_break = value; }
        public Action<AiAction> MainAction { get => m_action; set => m_action = value; }
        #endregion
        public AiAction()
        {
            m_status = AiActionStatus.None;
            m_multi = true;
        }
        public void DoAction()
        {
            m_action?.Invoke(this);
        }
        public void DoBreakAction()
        {
            m_break?.Invoke(this);
        }
    }
}
