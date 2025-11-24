using Common.Network.Packets.Aion;
using System.Linq;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_CreationPoints : ServerPacket
    {
        public override void WritePacket()
        {
            var player = Connection.AionConnection().Player;
            WriteInt(player.CPPoint);
            WriteInt(player.IsMaxLevel ? 0 : player.CPPointWithoutEstima);
            var cps = player.PlayerCpList.PlayerCPs;
            WriteShort(cps.Count());
            foreach (var cp in cps)
            {
                WriteInt(cp.Template.Id);
                WriteShort(cp.Point);
            }
        }
    }
}
