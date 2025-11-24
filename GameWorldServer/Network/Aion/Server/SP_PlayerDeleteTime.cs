using Common.Network.Packets.Aion;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_PlayerDeleteTime : ServerPacket
    {
        uint m_playerId;
        int m_deleteTime;

        public SP_PlayerDeleteTime(uint playerId, int deleteTime)
        {
            m_playerId = playerId;
            m_deleteTime = deleteTime;
        }

        public override void WritePacket()
        {
            WriteInt(0);
            WriteUInt(m_playerId);
            WriteInt(m_deleteTime);
        }
    }
}
