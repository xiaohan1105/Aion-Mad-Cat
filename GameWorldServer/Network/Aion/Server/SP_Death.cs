using Common.Network.Packets.Aion;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_Death : ServerPacket
    {
        #region Variables
        protected bool m_hasRebirth;
        protected bool m_hasItem;
        protected int m_kiskTime;
        protected byte m_type;
        protected bool m_invasion;
        #endregion
        public SP_Death(bool hasRebirth, bool hasItem, int kiskTime, byte type, bool invasion = false)
        {
            m_hasRebirth = hasRebirth;
            m_hasItem = hasItem;
            m_kiskTime = kiskTime;
            m_type = type;
            m_invasion = invasion;
        }
        public override void WritePacket()
        {
            WriteBool(m_hasRebirth);
            WriteBool(m_hasItem);
            WriteInt(m_kiskTime);
            WriteByte(m_type);
            WriteByte((byte)(m_invasion ? 0x80 : 0x00));
        }
    }
}
