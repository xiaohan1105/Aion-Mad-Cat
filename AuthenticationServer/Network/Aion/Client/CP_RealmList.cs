using AuthenticationServer.Models;
using AuthenticationServer.Network.Aion.Server;
using Common.Network.Packets.Aion;

namespace AuthenticationServer.Network.Aion.Client
{
    public class CP_RealmList : ClientPacket
    {
        int _accountId, _keyLogin;
        public override void ReadProcessPacket()
        {
            _accountId = ReadInt();
            _keyLogin = ReadInt();
        }
        public override void RunProcessPacket()
        {
            AuthenticationConnection con = (AuthenticationConnection)Connection;
            if (!con.Account.SessionKey.CheckLogin(_accountId, _keyLogin))
            {
                Connection.SendPacket(new SP_LoginFailed(AuthenticationResponse.LoadAcctInfoFailed));
                return;
            }
            Connection.SendPacket(new SP_RealmList());
        }
    }
}
