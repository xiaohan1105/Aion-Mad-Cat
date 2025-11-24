using Common.Network.Packets.Aion;
using GameWorldServer.Network.Aion.Server;
using System;
using System.Collections.Generic;
using System.Text;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_InitLoginToGame : ClientPacket
    {
        public override void ReadProcessPacket()
        {
            
        }

        public override void RunProcessPacket()
        {
            Connection.SendPacket(new SP_InitLoginToGame());
        }
    }
}
