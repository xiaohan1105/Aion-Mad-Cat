using AuthenticationServer.Database;
using AuthenticationServer.Network.Aion;
using AuthenticationServer.Network.Aion.Server;
using AuthenticationServer.Services;
using Common.Models;
using Common.Network.Packets.Aion;
using Common.Utilities;
using System;
using System.Collections.Generic;
using System.Text;

namespace AuthenticationServer.Network.Aion.Client
{
    public class CP_Reconnect : ClientPacket
    {
        int _accountId, _keyLogin, _reconnectKey;
        public override void ReadProcessPacket()
        {
            _accountId = ReadInt();
            _keyLogin = ReadInt();
            _reconnectKey = ReadInt();
        }
        public override void RunProcessPacket()
        {
            Account account = NetworkService.Instance.GetLoggedInAccount(_accountId);
            if(account != null)
            {
                if (account != null && account.SessionKey.CheckReconnect(_accountId, _keyLogin, _reconnectKey))
                {
                    account.SessionKey.KeyLogin = _keyLogin;
                    account.SessionKey.KeyReconnect = _reconnectKey;
                    Connection.Account = account;
                    Connection.SendPacket(new SP_Reconnect());
                    return;
                }
            }
            Connection.Close();
        }
    }
}
