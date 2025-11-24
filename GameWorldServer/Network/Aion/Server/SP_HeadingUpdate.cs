using Common.Network.Packets.Aion;
using System;
using System.Collections.Generic;
using System.Text;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_HeadingUpdate : ServerPacket
    {
        uint _objectId;
        byte _heading;

        public SP_HeadingUpdate(uint objectId, byte heading)
        {
            _objectId = objectId;
            _heading = heading;
        }

        public override void WritePacket()
        {
            WriteUInt(_objectId);
            WriteByte(_heading);
        }
    }
}
