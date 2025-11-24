using Common.Network.Packets.Aion;
using GameWorldServer.Network.Aion.Server;
using System;
using System.Collections.Generic;
using System.Text;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_ChatAuthentication : ClientPacket
    {
        public override void ReadProcessPacket()
        {
            ReadInt();//ObjectId
            ReadBytes(8);//Mac Address
        }

        public override void RunProcessPacket()
        {
            Connection.SendPacket(new SP_ChatInit());
        }
    }
}
