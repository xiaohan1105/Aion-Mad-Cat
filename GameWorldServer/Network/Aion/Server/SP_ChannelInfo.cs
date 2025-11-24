using Common.Network.Packets.Aion;
using GameWorldServer.Model.World;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_ChannelInfo : ServerPacket
    {
        public override void WritePacket()
        {
            WorldPosition position = ((AionClientConnection)Connection).Player.WorldPosition;
            WriteUInt(position.InstanceId);//Current Chanel
            WriteUInt(position.LevelRegion.Parent.WorldMapParent.ChannelCount);//Channel Count
        }
    }
}
