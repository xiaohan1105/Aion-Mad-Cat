using Common.Network.Packets.Aion;
using System;
using System.Collections.Generic;
using System.Text;

namespace AuthenticationServer.Network.Aion.Server
{
    public class SP_GameGuard : ServerPacket
    {
        public override void WritePacket()
        {
            WriteInt(Connection.GetHashCode());
            WriteBytes(new byte[16]);
        }
    }
}
