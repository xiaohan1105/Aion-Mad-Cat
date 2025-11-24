using AuthenticationServer.Network.Game.Server;
using Common.Network.Packets.Aion;
using Common.Utilities;
using System;
using System.Collections.Generic;
using System.Text;

namespace AuthenticationServer.Network.Game.Client
{
    public class CPG_Pong : ClientPacket
    {
        public override void ReadProcessPacket()
        {
           
        }

        public override void RunProcessPacket()
        {
            ((GameServerConnection)Connection).onResponse();
        }
    }
}
