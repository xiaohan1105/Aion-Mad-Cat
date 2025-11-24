using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Enums;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_PlayerLevelUpdate : ServerPacket
    {
        PlayerObject m_player;
        PlayerLevelChangeType m_type;

        public SP_PlayerLevelUpdate(PlayerObject player, PlayerLevelChangeType type)
        {
            m_player = player;
            m_type = type;
        }

        public override void WritePacket()
        {
            WriteUInt(m_player.ObjectId);
            WriteShort((short)m_type);
            WriteShort(m_player.Level);
            WriteShort(0);
        }
    }
}
