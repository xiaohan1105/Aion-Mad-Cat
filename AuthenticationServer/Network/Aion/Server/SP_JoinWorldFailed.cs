using AuthenticationServer.Models;
using Common.Network.Packets.Aion;

namespace AuthenticationServer.Network.Aion.Server
{
    public class SP_JoinWorldFailed : ServerPacket
    {
        AuthenticationResponse response;
        public SP_JoinWorldFailed(AuthenticationResponse resp)
        {
            response = resp;
        }
        public override void WritePacket()
        {
            WriteInt((int)response);
        }
    }
}
