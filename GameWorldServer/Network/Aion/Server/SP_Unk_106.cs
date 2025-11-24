using Common.Network.Packets.Aion;
using System;
using System.Collections.Generic;
using System.Text;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_Unk_106 : ServerPacket
    {
        public override void WritePacket()
        {
            WriteInt(777);
            WriteInt(0);
        }
    }
}
