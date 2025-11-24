using Common.Network.Packets.Aion;
using System;
using System.Collections.Generic;
using System.Text;

namespace GameWorldServer.Network.Login.Server
{
    public class SPL_AccountDisconnect : ServerPacket
    {
        int _accountId;

        public SPL_AccountDisconnect(int accountId)
        {
            _accountId = accountId;
        }

        public override void WritePacket()
        {
            WriteInt(_accountId);
        }
    }
}
