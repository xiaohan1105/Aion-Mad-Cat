using Common.Network.Packets.Aion;
using System;
using System.Collections.Generic;
using System.Text;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_SecurityToken : ServerPacket
    {
        public override void WritePacket()
        {
            WriteString("fddsjkfahldjghjfkda");
        }
    }
}
