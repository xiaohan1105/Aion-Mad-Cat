using AuthenticationServer.Network.Aion;
using Common.Models;
using Common.Network.Packets.Aion;
using System;
using System.Collections.Generic;
using System.Text;

namespace AuthenticationServer.Network.Aion.Server
{
    public class SP_Login : ServerPacket
    {
        public override void WritePacket()
        {
            Account account = Connection.Account;
            WriteInt(account.Id);
            WriteInt(account.SessionKey.KeyLogin);
            WriteLong(0);
            WriteInt(0x3ea);
            WriteBytes(new byte[28]);
        }
    }
}
