using Common.Network.Packets.Aion;
using Common.Utilities;
using GameWorldServer.Network.Aion;
using GameWorldServer.Network.Aion.Server;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_MacAddress : ClientPacket
    {
        public override void ReadProcessPacket()
        {
            byte unk = ReadByte();
            ReadBytes(4 * ReadShort());
            ((AionClientConnection)Connection).MacAddress = ReadString();
            ((AionClientConnection)Connection).HddSerial = ReadString();
            ((AionClientConnection)Connection).LocalIp = Utility.IntToIPAddress(ReadInt());
        }

        public override void RunProcessPacket()
        {
            Connection.SendPacket(new SP_MacAddress());
        }
    }
}
