using Common.Network.Packets.Aion;
using GameWorldServer.Network.Aion;
using System;
using System.Collections.Generic;
using System.Text;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_MacAddress : ServerPacket
    {
        public override void WritePacket()
        {
            WriteString(((AionClientConnection)Connection).MacAddress);
            WriteString(((AionClientConnection)Connection).HddSerial);
            WriteString(((AionClientConnection)Connection).LocalIp);
        }
    }
}
