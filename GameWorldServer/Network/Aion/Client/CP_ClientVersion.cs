using Common.Network.Packets.Aion;
using GameWorldServer.Network.Aion.Server;
using System;
using System.Collections.Generic;
using System.Text;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_ClientVersion : ClientPacket
    {
        short _version;
        public override void ReadProcessPacket()
        {
            _version = ReadShort();
        }

        public override void RunProcessPacket()
        {
            Connection.SendPacket(new SP_ServerVersion(_version));
            Connection.SendPacket(new SP_AfterTime());
            Connection.SendPacket(new SP_LoginWorldInfo());
        }
    }
}
