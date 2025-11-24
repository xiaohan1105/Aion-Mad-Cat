using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Services;

namespace GameWorldServer.Network.Aion.Client
{
    class CP_PlayerSelect : ClientPacket
    {
        uint m_playerId;
        public override void ReadProcessPacket()
        {
            m_playerId = ReadUInt();
        }

        public override void RunProcessPacket()
        {
            AionClientConnection connection = (AionClientConnection)Connection;
            PlayerService.SelectPlayer(ref connection, m_playerId);
        }
    }
}
