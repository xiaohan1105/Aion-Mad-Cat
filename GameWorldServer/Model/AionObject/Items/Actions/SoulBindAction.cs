using GameWorldServer.Model.AionObject.Items.Enums;
using GameWorldServer.Model.AionObject.Items.Services;
using GameWorldServer.Network.Aion.Server;

namespace GameWorldServer.Model.AionObject.Items.Actions
{
    public class SoulBindAction : AItemAction
    {
        #region Variables
        protected EquipmentSlot m_slot;
        #endregion
        #region Propertiess
        public override short StartCastAnimation => 4;
        public override short CancelCastAnimation => 7;
        public override short EndCastAnimation => 6;
        public override int CastingDelay => 3000;
        #endregion
        public SoulBindAction(EquipmentSlot slot)
        {
            m_slot = slot;
        }
        public override bool CanAction(ItemUseEnv itemUseEnv)
        {
            //TODO Check
            return true;
        }

        public override void CancelAction(ItemUseEnv itemUseEnv)
        {
            itemUseEnv.Player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_SOUL_BOUND_ITEM_CANCELED(itemUseEnv.UsingItem.Template.Description.AionId));
            base.CancelAction(itemUseEnv);
        }

        public override void Action(ItemUseEnv itemUseEnv)
        {
            itemUseEnv.UsingItem.SoulBound = true;

            ItemService.UpdateItem(itemUseEnv.Player, itemUseEnv.UsingItem, ItemUpdateType.StatsChange);

            itemUseEnv.Player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_SOUL_BOUND_ITEM_SUCCEED(itemUseEnv.UsingItem.Template.Description.AionId));

            itemUseEnv.Player.Equipment.EquipItem(itemUseEnv.UsingItem, m_slot);
        }
    }
}
