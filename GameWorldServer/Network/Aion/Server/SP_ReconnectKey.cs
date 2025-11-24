using Common.Models;
using Common.Network.Packets.Aion;
using System;
using System.Collections.Generic;
using System.Text;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_ReconnectKey : ServerPacket
    {
        public override void WritePacket()
        {
            WriteByte(0);
            WriteInt(Connection.Account.SessionKey.KeyReconnect);
        }
    }
}
