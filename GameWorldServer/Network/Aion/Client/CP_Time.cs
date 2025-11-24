using Common.Network.Packets.Aion;
using GameWorldServer.Network.Aion.Server;
using System;
using System.Collections.Generic;
using System.Text;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_Time : ClientPacket
    {
        int _nanoTime;
        public override void ReadProcessPacket()
        {
            _nanoTime = ReadInt();
        }

        public override void RunProcessPacket()
        {
            Connection.SendPacket(new SP_Time(_nanoTime));
        }
    }
}
