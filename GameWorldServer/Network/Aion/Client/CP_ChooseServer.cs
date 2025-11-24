using Common.Network.Packets.Aion;
using GameWorldServer.Network.Aion;
using GameWorldServer.Network.Aion.Services;
using GameWorldServer.Network.Login.Server;
using System;
using System.Collections.Generic;
using System.Text;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_ChooseServer : ClientPacket
    {
        public override void ReadProcessPacket()
        {

        }

        public override void RunProcessPacket()
        {
            NetworkService.Instance.ReconnectAccount(Connection.Account);
        }
    }
}
