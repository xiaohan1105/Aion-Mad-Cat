using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.Items;
using GameWorldServer.Model.AionObject.Items.Enums;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_InventoryUpdateItem : ServerPacket
    {
        ItemObject m_item;
        ItemUpdateType m_updateType;

        public SP_InventoryUpdateItem(ItemObject item, ItemUpdateType updateType)
        {
            m_item = item;
            m_updateType = updateType;
        }

        public override void WritePacket()
        {
            var player = ((AionClientConnection)Connection).Player;
            ItemPacket packet = new ItemPacket(player, m_item);
            WriteUInt(m_item.ObjectId);
            WriteAionDescription(m_item.Template.Description.AionId);
            switch (m_updateType)
            {
                case ItemUpdateType.EquipUnequip:
                    packet.Add(ItemBlobType.EquippedSlot);
                    break;
                case ItemUpdateType.Charge:
                    packet.Add(ItemBlobType.ConditioningInfo);
                    break;
                case ItemUpdateType.StatsChange:
                    if (m_item.Template.IsTwoHandWeapon)
                    {
                        packet.Add(ItemBlobType.CompositeItem);
                    }
                    packet.Add(ItemBlobType.ManaStoneInfo);
                    if (m_item.Template.CanPolish)
                        packet.Add(ItemBlobType.PolishInfo);
                    foreach (var modifire in m_item.AllBonuses)
                    {
                        packet.Add(ItemBlobType.BonusInfo, modifire);
                    }
                    break;
                default:
                    packet = ItemPacket.CreateItemPacket(player, m_item);
                    break;
            }
            packet.WriteBlob(this);
            if(m_updateType >= 0)
            {
                WriteShort((short)m_updateType);
            }
        }
    }
}
