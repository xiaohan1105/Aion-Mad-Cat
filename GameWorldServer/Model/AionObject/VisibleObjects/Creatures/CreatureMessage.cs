using Common.Network.Packets.Aion;
using GameWorldServer.Data.Templates.Models;
using GameWorldServer.Network.Aion.Server;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures
{
    public class CreatureMessage
    {
        #region Variables
        protected ServerPacket m_messagePacket;
        protected ACreatureObject m_sender;
        protected string m_message;
        protected ClientStringTemplate m_clientString;
        protected object[] m_stringParams;
        protected ChatType m_type;
        #endregion
        #region Properties
        public ServerPacket MessagePacket => m_messagePacket;
        public ACreatureObject Sender => m_sender;
        public ClientStringTemplate ClientStringTemplate => m_clientString;
        public string Message => m_message;
        #endregion
        public CreatureMessage(ACreatureObject sender, string message, ChatType type = ChatType.Normal)
        {
            m_sender = sender;
            m_message = message;
            m_type = type;

            m_messagePacket = new SP_Message(m_sender, m_type, m_message);
        }

        public CreatureMessage(ACreatureObject sender, ClientStringTemplate clientString, ChatType type = ChatType.Normal, params object[] stringParams)
        {
            m_sender = sender;
            m_clientString = clientString;
            m_type = type;
            m_stringParams = stringParams;

            if (clientString != null)
                m_messagePacket = new SP_SystemMessage(type, sender, clientString.AionId, stringParams);
        }
    }
}
