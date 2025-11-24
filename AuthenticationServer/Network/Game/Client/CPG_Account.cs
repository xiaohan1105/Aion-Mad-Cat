using AuthenticationServer.Models;
using AuthenticationServer.Network.Aion;
using AuthenticationServer.Network.Aion.Server;
using AuthenticationServer.Network.Game.Server;
using AuthenticationServer.Services;
using Common.Models;
using Common.Network.Packets.Aion;
using System;
using System.Collections.Generic;
using System.Text;

namespace AuthenticationServer.Network.Game.Client
{
    public class CPG_Account : ClientPacket
    {
        int _accountId, _keyLogin, _keyWorld1, _keyWorld2;
        public override void ReadProcessPacket()
        {
            _accountId = ReadInt();
            _keyLogin = ReadInt();
            _keyWorld1 = ReadInt();
            _keyWorld2 = ReadInt();
        }

        public override void RunProcessPacket()
        {
            Account account = NetworkService.Instance.GetLoggedInAccount(_accountId);
            Connection.SendPacket(new SPG_Account(account, account != null && account.SessionKey.CheckSessionKey(_accountId, _keyLogin, _keyWorld1, _keyWorld2)));
        }
    }
}
