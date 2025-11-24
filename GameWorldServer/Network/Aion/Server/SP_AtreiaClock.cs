using Common.Network.Packets.Aion;
using GameWorldServer.Model.Time.Services;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_AtreiaClock : ServerPacket
    {
        public override void WritePacket()
        {
            WriteInt(GameTimeService.Instance.Time);
        }
    }
}
