using Common.Models;
using Common.Network.Packets.Aion;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Text;

namespace GameWorldServer.Network.Login.Server
{
    public class SPL_AccountAuthentication : ServerPacket
    {
        SessionKey _seassonKey;

        public SPL_AccountAuthentication(SessionKey seassonKey)
        {
            _seassonKey = seassonKey;
        }
        public override void WritePacket()
        {
            WriteInt(_seassonKey.AccountId);
            WriteInt(_seassonKey.KeyLogin);
            WriteInt(_seassonKey.KeyWorld1);
            WriteInt(_seassonKey.KeyWorld2);
        }
    }
}
