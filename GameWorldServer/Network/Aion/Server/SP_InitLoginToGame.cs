using Common.Network.Packets.Aion;
using System;
using System.Collections.Generic;
using System.Text;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_InitLoginToGame : ServerPacket
    {
        public override void WritePacket()
        {
            WriteInt(0);
        }
    }
}
