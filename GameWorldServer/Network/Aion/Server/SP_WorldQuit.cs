using Common.Network.Packets.Aion;
using System;
using System.Collections.Generic;
using System.Text;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_WorldQuit : ServerPacket
    {
        bool EditMode;

        public SP_WorldQuit()
        {
            EditMode = false;
        }

        public SP_WorldQuit(bool editMode)
        {
            EditMode = editMode;
        }

        public override void WritePacket()
        {
            WriteInt(EditMode ? 2 : 1);
            WriteByte(0);
            WriteByte(0xFF);
            WriteByte(0xFF);
            WriteByte(0xFF);
            WriteByte(0xFF);
        }
    }
}
