using Common.Network.Packets.Aion;
using Common.Utilities;
using GameWorldServer.Config.Model;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Text;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_ServerVersion : ServerPacket
    {
        short _version;

        public SP_ServerVersion(short Version)
        {
            _version = Version;
        }

        public override void WritePacket()
        {
            if (_version < 213)
            {
                WriteByte(2);
            }
            else
            {
                WriteByte(0);
                WriteByte(GameConfig.Instance.ServerId); // ServerID
                WriteInt(200205);// start year month day
                WriteInt(191201);// start year month day
                WriteInt(0);//spacing
                WriteInt(200404);// year month day
                WriteInt(DateTime.Now.ToUnixSec());// Start Server Time in Seconds Unit
                WriteByte(0);
                WriteByte(2); // CountryCode
                WriteByte(1); // Server Mode
                WriteInt(DateTime.Now.ToUnixSec());
                WriteInt(0);
                WriteInt(0);
                WriteInt(0);
                WriteInt(68536);
                WriteBytes(new byte[20]);
                for (int i = 0; i < 11; i++)
                {
                    WriteInt(1000);
                }
                WriteShort(25600);
                WriteShort(0);
                WriteByte(0);
                WriteInt(1000);
                WriteShort(1);
                WriteByte(0);

                WriteBytes(Utility.IPAddressToByteArray("127.0.0.1"));
                WriteShort(10241);
            }
        }
    }
}
