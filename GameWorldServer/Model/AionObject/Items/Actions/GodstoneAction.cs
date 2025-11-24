using GameWorldServer.Model.AionObject.Items.Enums;
using GameWorldServer.Model.AionObject.Items.ItemStones;
using GameWorldServer.Model.AionObject.Items.Services;
using GameWorldServer.Model.World.Services;
using GameWorldServer.Network.Aion.Server;

namespace GameWorldServer.Model.AionObject.Items.Actions
{
    public class GodstoneAction : AItemAction
    {
        #region Variables
        protected long m_price;
        #endregion
        public override bool CanAction(ItemUseEnv itemUseEnv)
        {
            m_price = PricesService.Instance.GetIdianGodstonePrice(itemUseEnv.Player.Race, itemUseEnv.TargetItem);
            if (itemUseEnv.Player.Inventory.Kinah < m_price)
            {
                itemUseEnv.Player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_MSG_NOT_ENOUGH_KINA(m_price));
                return false;
            }
            return true;
        }

        public override void Action(ItemUseEnv itemUseEnv)
        {
            ItemService.DecreasedItem(itemUseEnv.Player, itemUseEnv.UsingItem);
            ItemService.RemoveKinah(itemUseEnv.Player, m_price);

            itemUseEnv.TargetItem.UnapplyGodstone(itemUseEnv.Player);

            if (itemUseEnv.TargetItem.Godstone == null)
                itemUseEnv.TargetItem.Godstone = new ItemGodstone(itemUseEnv.TargetItem, itemUseEnv.UsingItem.Template);
            else
                itemUseEnv.TargetItem.Godstone.Template = itemUseEnv.UsingItem.Template;

            ItemService.UpdateItem(itemUseEnv.Player, itemUseEnv.TargetItem, ItemUpdateType.StatsChange);

            itemUseEnv.TargetItem.ApplyGodstone(itemUseEnv.Player);
        }
    }
}
