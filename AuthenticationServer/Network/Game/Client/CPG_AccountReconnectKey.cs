using AuthenticationServer.Database;
using AuthenticationServer.Network.Aion;
using AuthenticationServer.Network.Game.Server;
using AuthenticationServer.Services;
using Common.Models;
using Common.Network.Packets.Aion;
using Common.Utilities;
using System;

namespace AuthenticationServer.Network.Game.Client
{
    /// <summary>
    /// Send Back reconnect key to game server
    /// </summary>
    public class CPG_AccountReconnectKey : ClientPacket
    {
        int _accountId, _reconnectKey;

        public override void ReadProcessPacket()
        {
            _accountId = ReadInt();
            _reconnectKey = ReadInt();
        }

        public override void RunProcessPacket()
        {
            Account account = NetworkService.Instance.GetLoggedInAccount(_accountId);
            if(account != null)
            {
                account.SessionKey.KeyReconnect = _reconnectKey;
            }
        }
    }
}
