using Common.Network.Packets.Aion;
using System;
using System.Collections.Generic;
using System.Text;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_Unk_A5 : ServerPacket
    {
        byte _value;

        public SP_Unk_A5(int value)
        {
            _value = (byte)value;
        }

        public override void WritePacket()
        {
            WriteByte(_value);
            WriteShort(0);
        }
    }
}
