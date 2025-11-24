using Common.Network.Packets.Aion;
using System;
using System.Collections.Generic;
using System.Text;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_ChooseServer : ServerPacket
    {
        int _key;

        public SP_ChooseServer(int key)
        {
            _key = key;
        }

        public override void WritePacket()
        {
            WriteByte(0);
            WriteInt(_key);
        }
    }
}
