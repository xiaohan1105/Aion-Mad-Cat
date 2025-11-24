using GameWorldServer.Model.AionObject.VisibleObjects.Creatures;

namespace GameWorldServer.Model.Ai
{
    public class AiMessage
    {
        #region Variables
        protected ACreatureObject m_sender;
        protected int m_messageType;
        protected string m_param1;
        protected string m_param2;
        protected string m_param3;
        protected ACreatureObject m_paramObject;
        #endregion
        #region Protected
        public ACreatureObject Sender => m_sender;
        public int MessageType => m_messageType;
        public string Param1 => m_param1;
        public string Param2 => m_param2;
        public string Param3 => m_param3;
        public ACreatureObject ParamObject => m_paramObject;
        #endregion
        public AiMessage(ACreatureObject sender, int messageType, string param1, string param2, string param3, ACreatureObject paramObject)
        {
            m_sender = sender;
            m_messageType = messageType;
            m_param1 = param1;
            m_param2 = param2;
            m_param3 = param3;
            m_paramObject = paramObject;
        }
    }
}
