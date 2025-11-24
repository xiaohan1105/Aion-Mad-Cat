using AuthenticationServer.Models;
using Common.Network.Packets.Aion;

namespace AuthenticationServer.Network.Aion.Server
{
    public class SP_LoginFailed : ServerPacket
    {
        AuthenticationResponse resp;
        public SP_LoginFailed(AuthenticationResponse response)
        {
            resp = response;
        }

        public override void WritePacket()
        {
            WriteInt((int)resp);
        }
    }
}
