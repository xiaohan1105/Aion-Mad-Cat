using Common.Network.Packets.Aion;
using System;
using System.Collections.Generic;
using System.Text;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_EnterWorldAccepted : ServerPacket
    {
        public override void WritePacket()
        {
            WriteByte(0);
            WriteByte(0);
            WriteByte(0);
        }
    }
}
