using Common.Network.Packets.Aion;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_BindPosition : ServerPacket
    {
        public override void WritePacket()
        {
            var player = Connection.AionConnection().Player;
            WriteByte(0);//type mask TODO 0 => simple, 4 => kisk
            WriteBool(true);
            var bind = player.BindPosition;
            WriteInt(bind.WorldId);
            WritePosition(bind.Position);
            WriteUInt(0);//Kisk object id
        }
    }
}
