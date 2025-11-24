using GameWorldServer.Model.AionObject.Items.Services;
using GameWorldServer.Model.World.Services;
using GameWorldServer.Network.Aion.Server;

namespace GameWorldServer.Model.AionObject.Items.Actions
{
    public class ItemEnchantmentAction : AItemAction
    {
        #region Variables
        protected int m_materialItemId;
        protected long m_materialCount;
        protected long m_playerMaterialCount;

        protected long m_price;

        protected bool m_success;
        #endregion
        #region Properties
        public override int CastingDelay => 5000;
        #endregion
        public ItemEnchantmentAction(int materialItemId)
        {
            m_materialItemId = materialItemId;
        }
        public override bool CanAction(ItemUseEnv itemUseEnv)
        {
            if (itemUseEnv.TargetItem.Template.NoEnchant)
            {
                itemUseEnv.Player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_ENCHANT_ITEM_IT_CAN_NOT_BE_ENCHANTED(itemUseEnv.TargetItem.Template.Description.AionId));
                return false;
            }

            if (itemUseEnv.TargetItem.Template.Authorizenable) return true;

            m_price = PricesService.Instance.GetEnchantmentPrice(itemUseEnv.Player.Race, itemUseEnv.TargetItem);
            m_materialCount = itemUseEnv.UsingItem.Template.SubEnchantMaterialMany;
            if (m_materialItemId != 0)
            {
                m_playerMaterialCount = itemUseEnv.Player.Inventory.GetCount(m_materialItemId);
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

            byte newLevel, oldLevel = itemUseEnv.TargetItem.Template.Authorizenable ? itemUseEnv.TargetItem.AuthorizeLevel : itemUseEnv.TargetItem.EnchantLevel;

            m_success = ItemEnchantmentService.EnchantmentItemSuccess(itemUseEnv.Player, itemUseEnv.UsingItem, itemUseEnv.TargetItem, m_materialItemId, out newLevel);

            if (!m_success && itemUseEnv.TargetItem.Template.IsEstima)
            {
                ItemService.DecreasedItem(itemUseEnv.Player, itemUseEnv.TargetItem);
                return;
            }
            ItemEnchantmentService.EnchantmentItem(itemUseEnv.Player, itemUseEnv.TargetItem, newLevel - oldLevel);
        }
    }
}
