using Common.Network.Packets.Aion;
using GameWorldServer.Network.Login.Server;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;

namespace GameWorldServer.Network.Login.Client
{
    public class CPL_Pong : ClientPacket
    {
        public override void ReadProcessPacket()
        {
            
        }

        public override void RunProcessPacket()
        {
            Connection.SendPacket(new SPL_Ping());
        }
    }
}
