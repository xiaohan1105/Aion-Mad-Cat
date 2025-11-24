using Common.Network.Packets.Aion;
using System;
using System.Collections.Generic;
using System.Text;

namespace AuthenticationServer.Network.Game.Server
{
    public class SPG_AccountReconnectKey : ServerPacket
    {
        int _accountId, _reconnectKey;

        public SPG_AccountReconnectKey(int accountId, int reconnectKey)
        {
            _accountId = accountId;
            _reconnectKey = reconnectKey;
        }

        public override void WritePacket()
        {
            WriteInt(_accountId);
            WriteInt(_reconnectKey);
        }
    }
}
