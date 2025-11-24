using Common.Network.Packets.Aion;
using Common.Utilities;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_Time : ServerPacket
    {
        int _time;
        public SP_Time(int clientTime)
        {
            _time = clientTime;
        }

        public override void WritePacket()
        {
            WriteInt(Utility.CurrentUnixSec); // Server Time
            WriteInt(_time); // Client Time
        }
    }
}