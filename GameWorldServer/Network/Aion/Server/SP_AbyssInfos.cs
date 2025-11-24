using Common.Network.Packets.Aion;
using GameWorldServer.Model.Abyss;
using GameWorldServer.Model.Abyss.Services;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_AbyssInfos : ServerPacket
    {
        public override void WritePacket()
        {
            var infos = AbyssService.Instance.AbyssInfos;
            WriteBool(false);//Update
            WriteShort(infos.Count());//count

            foreach (var abyssInfo in infos)
            {
                WriteInt(abyssInfo.AbyssId);
                var guild = abyssInfo.Guild;//TODO
                WriteUInt(0);//Legion Id
                //Legion data
                WriteInt(0);
                WriteByte(0);
                WriteByte(0);
                WriteByte(0);
                WriteByte(0);

                WriteByte((byte)abyssInfo.Race);
                WriteByte(0);//Vulnerable mask
                WriteBool(false);//Can teleport
                WriteBool(false);//next state

                WriteShort(0);
                WriteShort(0);

                WriteInt(0);

                WriteInt(37);
                WriteInt(0);
                WriteInt(0);
                WriteInt(0);
                WriteInt(0);

                WriteInt(0);
            }
        }
    }
}
