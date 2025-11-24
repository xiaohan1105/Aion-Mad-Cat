using AuthenticationServer.Services;
using Common.Network.Packets.Aion;
using System;
using System.Collections.Generic;
using System.Text;

namespace AuthenticationServer.Network.Game.Client
{
    public class CPG_AccountDisconnect : ClientPacket
    {
        int _accountId;

        public override void ReadProcessPacket()
        {
            _accountId = ReadInt();
        }

        public override void RunProcessPacket()
        {
            NetworkService.Instance.LogoutAccount(_accountId);
            RealmService.Instance.RemoveAccount(((GameServerConnection)Connection).ServerId, _accountId);
        }
    }
}
