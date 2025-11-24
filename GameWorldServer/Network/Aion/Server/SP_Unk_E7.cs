using Common.Network.Packets.Aion;
using System;
using System.Collections.Generic;
using System.Text;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_Unk_7E : ServerPacket
    {
        byte _value;

        public SP_Unk_7E(int value)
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
