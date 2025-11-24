using Common.Models;
using Common.Network.Packets.Aion;
using GameWorldServer.Network.Aion;
using GameWorldServer.Network.Aion.Server;
using GameWorldServer.Network.Aion.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace GameWorldServer.Network.Login.Client
{
    public class CPL_AccountDisconnect : ClientPacket
    {
        int _accountId;

        public override void ReadProcessPacket()
        {
            _accountId = ReadInt();
        }

        public override void RunProcessPacket()
        {
            Account account = NetworkService.Instance.GetLogginedAccount(_accountId);
            if(account != null && account.Connection != null)
            {
                account.Connection.SendPacket(new SP_WorldQuit(), true);
            }
            NetworkService.Instance.LogoutAccount(_accountId);
        }
    }
}
