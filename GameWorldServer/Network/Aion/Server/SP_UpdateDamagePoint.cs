using Common.Network.Packets.Aion;

namespace GameWorldServer.Network.Aion.Server
{
    internal class SP_UpdateDamagePoint : ServerPacket
    {
        uint m_playerId;
        int m_damagePoint;

        public SP_UpdateDamagePoint(uint playerId, int damagePoint)
        {
            m_playerId = playerId;
            m_damagePoint = damagePoint;
        }

        public override void WritePacket()
        {
            WriteUInt(m_playerId);
            WriteShort(m_damagePoint);
        }
    }
}
