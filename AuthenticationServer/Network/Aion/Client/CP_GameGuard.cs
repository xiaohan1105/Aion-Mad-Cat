using AuthenticationServer.Models;
using AuthenticationServer.Network.Aion.Server;
using Common.Network.Packets.Aion;
using Common.Utilities;

namespace AuthenticationServer.Network.Aion.Client
{
    public class CP_GameGuard : ClientPacket
    {
        int _sessionId;
        public override void ReadProcessPacket()
        {
            _sessionId = ReadInt();
        }

        public override void RunProcessPacket()
        {
            if (_sessionId != Connection.GetHashCode())
            {
                Log.Hack("GameGuard SessionID != Connection.HashCode");
                Connection.SendPacket(new SP_LoginFailed(AuthenticationResponse.NoInfoAvailable));
                return;
            }
            Connection.SendPacket(new SP_GameGuard());
        }
    }
}
