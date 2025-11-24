using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.Items;
using GameWorldServer.Model.AionObject.Items.Enums;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_EquipItem : ClientPacket
    {
        protected uint m_itemObjectId;
        protected EquipmentSlot m_slot;
        protected ItemEquipAction m_action;
        public override void ReadProcessPacket()
        {
            m_action = (ItemEquipAction)ReadByte();
            m_slot = (EquipmentSlot)ReadLong();
            m_itemObjectId = ReadUInt();
        }

        public override void RunProcessPacket()
        {
            var player = ((AionClientConnection)Connection).Player;
            ItemObject resultItem = player.Inventory[m_itemObjectId];
            if (resultItem == default || resultItem == null) return;
            switch (m_action)
            {
                case ItemEquipAction.Equip:
                    player.Equipment.EquipItem(resultItem, m_slot);
                    break;
                case ItemEquipAction.UnEquip:
                    player.Equipment.UnEquipItem(resultItem);
                    break;
                case ItemEquipAction.SwitchEquip:
                    break;
            }
        }
    }
}
