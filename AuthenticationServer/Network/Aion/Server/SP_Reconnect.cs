using AuthenticationServer.Network.Aion;
using Common.Models;
using Common.Network.Packets.Aion;
using System;
using System.Collections.Generic;
using System.Text;

namespace AuthenticationServer.Network.Aion.Server
{
    public class SP_Reconnect : ServerPacket
    {
        public override void WritePacket()
        {
            Account account = Connection.Account;
            WriteInt(account.Id);
            WriteInt(account.SessionKey.KeyLogin);
            WriteByte(0);
        }
    }
}
