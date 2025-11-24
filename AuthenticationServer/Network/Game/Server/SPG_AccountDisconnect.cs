using Common.Network.Packets.Aion;
using System;
using System.Collections.Generic;
using System.Text;

namespace AuthenticationServer.Network.Game.Server
{
    public class SPG_AccountDisconnect : ServerPacket
    {
        int _accountId;

        public SPG_AccountDisconnect(int accountId)
        {
            _accountId = accountId;
        }

        public override void WritePacket()
        {
            WriteInt(_accountId);
        }
    }
}
