using Common.Network.Packets.Aion;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_Reidentify : ServerPacket
    {
        uint objId;
        int id;
        uint tobjId;
        short group;

        public SP_Reidentify(uint objId, int id, uint tobjId, short group)
        {
            this.objId = objId;
            this.id = id;
            this.tobjId = tobjId;
            this.group = group;
        }

        public override void WritePacket()
        {
            WriteUInt(objId);
            WriteUInt(tobjId);
            WriteShort(group);
            WriteByte(0);
            WriteInt(id);
            Skip(47 + 120);
            WriteByte(1);
            WriteByte(1);
        }
    }
}
