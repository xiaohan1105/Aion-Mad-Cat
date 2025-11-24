using Common.Network.Packets.Aion;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_PlayerRestore : ServerPacket
    {
        uint m_playerId;
        bool m_success;

        public SP_PlayerRestore(uint playerId, bool success)
        {
            m_playerId = playerId;
            m_success = success;
        }

        public override void WritePacket()
        {
            WriteInt(m_success ? 0x00 : 0x10);
            WriteUInt(m_playerId);
        }
    }
}
