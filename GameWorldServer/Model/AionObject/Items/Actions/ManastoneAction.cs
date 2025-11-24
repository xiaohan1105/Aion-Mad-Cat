using GameWorldServer.Data;
using GameWorldServer.Database;
using GameWorldServer.Model.AionObject.Items.Enums;
using GameWorldServer.Model.AionObject.Items.ItemStones;
using GameWorldServer.Model.AionObject.Items.Services;
using GameWorldServer.Model.World.Services;
using GameWorldServer.Network.Aion.Server;

namespace GameWorldServer.Model.AionObject.Items.Actions
{
    public class ManastoneAction : AItemAction
    {
        #region Variables
        protected bool m_manastoneSlot;
        protected long m_price;

        protected int m_materialItemId;
        protected long m_materialCount;
        protected long m_playerMaterialCount;

        protected bool m_success;
        #endregion
        public override int CastingDelay => 5000;
        public ManastoneAction(bool manastoneSlot, int materialItemId)
        {
            m_manastoneSlot = manastoneSlot;
            m_materialItemId = materialItemId;
        }
        public override bool CanAction(ItemUseEnv itemUseEnv)
        {
            if (m_manastoneSlot && itemUseEnv.TargetItem.ManastoneCount >= itemUseEnv.TargetItem.OptionSlotValue)
            {
                itemUseEnv.CancelCast();
                return false;
            }
            else if (itemUseEnv.TargetItem.HasCompound && itemUseEnv.TargetItem.CompoundManastoneCount >= itemUseEnv.TargetItem.CompoundOptionSlotValue)
            {
                itemUseEnv.CancelCast();
                return false;
            }

            m_price = PricesService.Instance.GetManastonePrice(itemUseEnv.Player.Race, itemUseEnv.TargetItem);
            m_materialCount = itemUseEnv.UsingItem.Template.SubEnchantMaterialMany;
            if (m_materialItemId != 0)
            {
                var template = DataManager.Instance.ItemTemplates[m_materialItemId];
                if (template.TargetItemLevelMin > itemUseEnv.TargetItem.Template.Level && template.TargetItemLevelMax < itemUseEnv.TargetItem.Template.Level)
                {
                    itemUseEnv.Player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_ITEM_ENCHANT_ASSISTANT_NO_RIGHT_ITEM);
                    return false;
                }
                m_playerMaterialCount = itemUseEnv.Player.Inventory.GetCount(m_materialItemId) * (itemUseEnv.TargetItem.ManastoneCount + 1);
                if (m_playerMaterialCount < m_materialCount)
                {
                    m_materialCount -= m_playerMaterialCount;
                    m_price += (PricesService.Instance.GetSupplementPrice(itemUseEnv.Player.Race, m_materialItemId) * m_materialCount);
                }
            }
            if (itemUseEnv.Player.Inventory.Kinah < m_price)
            {
                itemUseEnv.Player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_MSG_NOT_ENOUGH_KINA(m_price));
                return false;
            }
            return true;
        }

        public override void SetEndAnimation(ItemUseEnv itemUseEnv)
        {
            itemUseEnv.CastAnimationId = (short)(m_success ? 1 : 2);
        }

        public override void Action(ItemUseEnv itemUseEnv)
        {
            ItemService.DecreasedItem(itemUseEnv.Player, itemUseEnv.UsingItem);

            ItemService.RemoveKinah(itemUseEnv.Player, m_price);

            if (m_materialItemId != 0 && m_playerMaterialCount > 0)
                ItemService.DecreasedItem(itemUseEnv.Player, m_materialItemId, m_playerMaterialCount);

            m_success = ItemEnchantmentService.ManastoneSuccess(itemUseEnv.Player, itemUseEnv.UsingItem, itemUseEnv.TargetItem, m_materialItemId, m_manastoneSlot);

            if (m_success)
            {
                itemUseEnv.TargetItem.UnapplyManastones(itemUseEnv.Player);

                ItemManastone manastone;
                if (m_manastoneSlot)
                {
                    byte slot = itemUseEnv.TargetItem.LookupFreeManastoneSlot;
                    itemUseEnv.TargetItem.SetManastone(manastone = new ItemManastone(itemUseEnv.TargetItem, itemUseEnv.UsingItem.Template, slot), slot);
                }
                else
                {
                    byte slot = itemUseEnv.TargetItem.LookupFreeManastoneSlot;
                    itemUseEnv.TargetItem.SetCompoundManastone(manastone = new ItemManastone(itemUseEnv.TargetItem, itemUseEnv.UsingItem.Template, slot), slot);
                }

                ItemService.UpdateItem(itemUseEnv.Player, itemUseEnv.TargetItem, ItemUpdateType.StatsChange);

                itemUseEnv.TargetItem.ApplyManastones(itemUseEnv.Player);

                itemUseEnv.Player.PlayerStats.UpdateStatInfo();
            }
            else
            {
                itemUseEnv.Player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_GIVE_ITEM_OPTION_FAILED(itemUseEnv.TargetItem.Template.Description.AionId));
            }
        }
    }
}
