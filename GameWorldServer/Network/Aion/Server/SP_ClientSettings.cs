using Common.Network.Packets.Aion;
using System;
using System.Collections.Generic;
using System.Text;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_ClientSettings : ServerPacket
    {
        byte[] _data;
        byte _type;

        public SP_ClientSettings(byte[] data, byte type)
        {
            _data = data;
            _type = type;
        }

        public override void WritePacket()
        {
            WriteByte(_type);
            WriteShort(0x1c00);
            WriteBytes(_data);
            if (0x1c00 > _data.Length)
                WriteBytes(new byte[0x1c00 - _data.Length]);
        }
    }
}
