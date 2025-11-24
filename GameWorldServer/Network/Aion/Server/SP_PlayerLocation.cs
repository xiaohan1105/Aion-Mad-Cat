using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_PlayerLocation : ServerPacket
    {
        PlayerObject m_player;

        public SP_PlayerLocation(PlayerObject player)
        {
            m_player = player;
        }

        public override void WritePacket()
        {
            WriteInt(m_player.WorldPosition.WorldId);
            WriteInt(m_player.WorldPosition.WorldId);
            WriteInt(0);
            WriteBool(false);
            WritePosition(m_player.WorldPosition.Position);
            WriteByte(m_player.WorldPosition.Heading);
            WriteInt(0);
            WriteInt(0);
            WriteInt(0);
            WriteByte(0);
            WriteInt(0);
            WriteByte(0);
        }
    }
}
