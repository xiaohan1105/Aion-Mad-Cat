using Common.Models;
using Common.Network.Packets.Aion;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_AccountInfo : ServerPacket
    {
        public override void WritePacket()
        {
            Account account = Connection.Account;
            WriteBool(account.AccessLevel > 0);
            WriteByte(0);
            WriteShort(0);
            WriteInt(0);
            WriteInt(0);
            WriteInt(0);
            WriteInt(0);
            WriteByte(0);

            WriteInt(0);//Mask
            WriteInt(0);
            WriteInt(0);//Mask
            WriteInt(0);//Account Type
            for (int i = 0; i < 12; i++)
            {
                WriteInt(0);
            }
        }
    }
}
