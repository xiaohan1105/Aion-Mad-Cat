using Common.Network.Packets.Aion;
using System;
using System.Collections.Generic;
using System.Text;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_LoginWorldInfo : ServerPacket
    {
        public override void WritePacket()
        {
            WriteBytes(new byte[14]);
            WriteByte(1);
            WriteByte(94);
            WriteByte(1);
            WriteByte(1);
            WriteByte(5);
            WriteByte(15);
            WriteByte(10);
            WriteByte(1);
            WriteByte(1);
            WriteByte(10);
            WriteByte(1);
            WriteByte(2);
            WriteByte(0);
            WriteByte(20);//Character Reentry Time
            WriteByte(0);//Decor
            WriteByte(0);// Main City Event decor
            WriteBytes(new byte[3]);
            WriteByte(4);
            WriteByte(1);
            WriteBytes(new byte[5]);
            WriteByte(1);
            WriteByte(1);
            WriteByte(1);
            WriteShort(0);
            WriteByte(0x80);
            WriteByte(63);
            WriteByte(1);
            WriteByte(19);
            WriteBytes(new byte[3]);
            WriteByte(1);
            WriteByte(0xAA);
            WriteByte(5);
            WriteShort(0);
            WriteByte(1);
            WriteByte(8);
            WriteShort(0);
            WriteByte(0x80);
            WriteByte(63);
            WriteBytes(new byte[10]);
        }
    }
}
