using Common.Network.Packets.Aion;
using System;
using System.Collections.Generic;
using System.Text;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_ChatInit : ServerPacket
    {
        public override void WritePacket()
        {
            WriteInt(0);
            WriteByte(0);
        }
    }
}
