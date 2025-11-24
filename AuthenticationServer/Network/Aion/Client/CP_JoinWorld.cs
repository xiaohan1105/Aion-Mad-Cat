using AuthenticationServer.Models;
using AuthenticationServer.Network.Aion;
using AuthenticationServer.Network.Aion.Server;
using AuthenticationServer.Services;
using Common.Network.Packets.Aion;

namespace AuthenticationServer.Network.Aion.Client
{
    public class CP_JoinWorld : ClientPacket
    {
        int _accountId, _keyLogin;
        byte _serverId;
        public override void ReadProcessPacket()
        {
            _accountId = ReadInt();
            _keyLogin = ReadInt();
            _serverId = ReadByte();

        }
        public override void RunProcessPacket()
        {
            AuthenticationConnection con = (AuthenticationConnection)Connection;
            if (!con.Account.SessionKey.CheckLogin(_accountId, _keyLogin))
            {
                Connection.SendPacket(new SP_JoinWorldFailed(AuthenticationResponse.LoadAcctInfoFailed));
                return;
            }

            Connection.SendPacket(new SP_JoinWorld(_serverId));
            RealmService.Instance.AddAccount(_serverId, _accountId);
            NetworkService.Instance.UpdateServerId(_serverId, _accountId);
        }
    }
}
