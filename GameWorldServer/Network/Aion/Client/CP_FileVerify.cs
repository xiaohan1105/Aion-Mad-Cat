using Common.Network.Packets.Aion;
using Common.Utilities;
using System;
using System.Collections.Generic;
using System.Text;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_FileVerify : ClientPacket
    {
        public override void ReadProcessPacket()
        {
            ReadByte();//unk0
            Log.Debug(ReadString());
        }

        public override void RunProcessPacket()
        {
            
        }
    }
}
