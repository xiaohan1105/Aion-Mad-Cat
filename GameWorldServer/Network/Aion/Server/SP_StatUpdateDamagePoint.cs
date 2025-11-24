using Common.Network.Packets.Aion;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_StatUpdateDamagePoint : ServerPacket
    {
        int m_damagePoint;

        public SP_StatUpdateDamagePoint(int damagePoint)
        {
            m_damagePoint = damagePoint;
        }

        public override void WritePacket()
        {
            WriteShort(m_damagePoint);
        }
    }
}
