using Common.Network.Packets.Aion;
using System;
using System.Collections.Generic;
using System.Text;

namespace GameWorldServer.Network.Login.Server
{
    public class SPL_AccountReconnectKey : ServerPacket
    {
        int _accountId, _reconnectKey;

        public SPL_AccountReconnectKey(int accountId, int reconnectKey)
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
