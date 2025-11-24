using AuthenticationServer.Network.Aion;
using Common.Network.Packets.Aion;
using System;
using System.Collections.Generic;
using System.Text;

namespace AuthenticationServer.Network.Aion.Server
{
    public class SP_Init : ServerPacket
    {
        public override void WritePacket()
        {
            Crypted = false;

            WriteInt(Connection.GetHashCode()); // SessionID
            WriteInt(0xc621); // AION Protocol Revision
            WriteBytes(((AuthenticationCrypter)Connection.Crypter).EncryptedRSAModulus); // RSA Public Key

            WriteBytes(new byte[16]); // Unknown
            WriteBytes(((AuthenticationCrypter)Connection.Crypter).PlayerKey); // Blowfish Key
            WriteInt(197635);
            WriteInt(2097152);
        }
    }
}
