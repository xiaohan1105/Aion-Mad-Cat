using Common.Network.Packets.Aion;
using GameWorldServer.Network.Aion;
using System;
using System.Collections.Generic;
using System.Text;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_CryptKey : ServerPacket
    {
        public override void WritePacket()
        {
            AionClientConnection con = (AionClientConnection)Connection;
            int key = ((GameWorldCrypter)con.Crypter).crypt.enableKey();
            WriteInt(key);
        }
    }
}
