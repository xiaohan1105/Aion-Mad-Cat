using Common.Network.Packets.Aion;
using GameWorldServer.Model.World.Services;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_HotspotTeleport : ClientPacket
    {
        byte m_action;
        int m_airportId;
        int m_price, unk;

        public override void ReadProcessPacket()
        {
            m_action = ReadByte();
            if (m_action == 1)
            {
                m_airportId = ReadInt();
                m_price = ReadInt();
                unk = ReadInt();
            }
        }

        public override void RunProcessPacket()
        {
            if (m_action == 1)
                TeleportService.TeleportToHotsport(((AionClientConnection)Connection).Player, m_airportId, m_price);
        }
    }
}
