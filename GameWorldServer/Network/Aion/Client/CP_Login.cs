using Common.Models;
using Common.Network.Packets.Aion;
using GameWorldServer.Network.Aion.Services;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_Login : ClientPacket
    {
        int _keyWorld2, _keyWorld1, _accountId, _keyLogin;
        public override void ReadProcessPacket()
        {
            _keyWorld2 = ReadInt();
            _keyWorld1 = ReadInt();
            _accountId = ReadInt();
            _keyLogin = ReadInt();
            ReadInt();//Unk
            ReadInt();//Unk
        }

        public override void RunProcessPacket()
        {
            Connection.Account = new Account(_accountId)
            {
                SessionKey = new SessionKey(_accountId)
                {
                    KeyLogin = _keyLogin,
                    KeyWorld1 = _keyWorld1,
                    KeyWorld2 = _keyWorld2
                }
            };
            NetworkService.Instance.AuthenticationRequest(Connection.Account);
        }
    }
}
