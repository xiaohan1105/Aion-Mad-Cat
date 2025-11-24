using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.Items.Containers;
using GameWorldServer.Model.AionObject.Items.Enums;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_StorageSizeUpdate : ServerPacket
    {
        Storage m_storage;

        public SP_StorageSizeUpdate(Storage storage)
        {
            m_storage = storage;
        }

        public override void WritePacket()
        {
            WriteByte(0);
            WriteByte((byte)m_storage.StorageType);
            WriteInt(m_storage.Count);
            WriteByte(m_storage.CubeLevel);
            WriteShort(0);
        }
    }
}
