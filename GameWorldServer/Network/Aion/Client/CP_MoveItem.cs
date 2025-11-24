using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.Items.Enums;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_MoveItem : ClientPacket
    {
        protected uint m_itemObjectId;
        protected StorageType m_source, m_destination;
        protected short m_slot;

        public override void ReadProcessPacket()
        {
            m_itemObjectId = ReadUInt();
            m_source = (StorageType)ReadByte();
            m_destination = (StorageType)ReadByte();
            m_slot = ReadShort();
        }

        public override void RunProcessPacket()
        {
            Connection.AionConnection().Player.PlayerController.MoveItem(m_itemObjectId, m_source, m_destination, m_slot);
        }
    }
}
