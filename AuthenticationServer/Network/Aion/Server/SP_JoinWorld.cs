using AuthenticationServer.Network.Aion;
using Common.Models;
using Common.Network.Packets.Aion;
using System;
using System.Collections.Generic;
using System.Text;

namespace AuthenticationServer.Network.Aion.Server
{
    public class SP_JoinWorld : ServerPacket
    {
        byte serverId;
        public SP_JoinWorld(byte serverId)
        {
            this.serverId = serverId;
        }
        public override void WritePacket()
        {
            Account account = Connection.Account;
            WriteInt(account.SessionKey.KeyWorld1);
            WriteInt(account.SessionKey.KeyWorld2);
            WriteByte(serverId);
        }
    }
}
