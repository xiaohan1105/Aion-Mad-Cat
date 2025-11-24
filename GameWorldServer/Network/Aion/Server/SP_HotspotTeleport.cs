using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_HotspotTeleport : ServerPacket
    {
        byte m_action;
        PlayerObject m_player;
        int m_airportId;
        int m_delayTime;

        public SP_HotspotTeleport(byte action, PlayerObject player, int airportId = 0, int delayTime = 0)
        {
            m_action = action;
            m_player = player;
            m_airportId = airportId;
            m_delayTime = delayTime;
        }

        public override void WritePacket()
        {
            switch (m_action)
            {
                case 0:
                    WriteUInt(m_player.ObjectId);
                    break;
                case 1:
                    WriteUInt(m_player.ObjectId);
                    WriteInt(m_airportId);
                    break;
                case 2:
                    WriteUInt(m_player.ObjectId);
                    break;
                case 3:
                    WriteUInt(m_player.ObjectId);
                    WriteInt(m_airportId);
                    WriteInt(m_delayTime);
                    break;
                default:
                    break;
            }
        }
    }
}
