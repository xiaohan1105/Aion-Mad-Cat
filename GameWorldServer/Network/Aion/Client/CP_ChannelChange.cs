using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.World.Services;
using GameWorldServer.Network.Aion.Server;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_ChannelChange : ClientPacket
    {
        protected uint m_channelId;

        public override void ReadProcessPacket()
        {
            m_channelId = ReadUInt();
        }

        public override void RunProcessPacket()
        {
            PlayerObject player = ((AionClientConnection)Connection).Player;
            WorldService.Instance.Despawn(player);
            WorldService.Instance.SetPosition(player, player.WorldPosition.WorldId, player.WorldPosition.Position, player.WorldPosition.Heading, m_channelId);
            player.SendPacket(new SP_ChannelInfo());
            player.SendPacket(new SP_PlayerLocation(player));
        }
    }
}
