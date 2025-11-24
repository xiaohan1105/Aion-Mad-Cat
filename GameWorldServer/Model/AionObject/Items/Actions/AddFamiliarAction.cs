using GameWorldServer.Model.AionObject.Items.Services;
using GameWorldServer.Model.AionObject.VisibleObjects.Familiars.Services;
using GameWorldServer.Network.Aion.Server;

namespace GameWorldServer.Model.AionObject.Items.Actions
{
    public class AddFamiliarAction : AItemAction
    {
        public override bool CanAction(ItemUseEnv itemUseEnv)
        {
            return true;
        }
        public override void Action(ItemUseEnv itemUseEnv)
        {
            ItemService.DecreasedItem(itemUseEnv.Player, itemUseEnv.UsingItem);

            var template = FamiliarService.GetFamiliarTemplate(itemUseEnv.UsingItem.Template.FamiliarContract);

            FamiliarService.AddFamiliar(itemUseEnv.Player, template);
        }

        public override void CancelAction(ItemUseEnv itemUseEnv)
        {
            base.CancelAction(itemUseEnv);
            itemUseEnv.Player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_ITEM_CANCELED(itemUseEnv.UsingItem.Template.Description.AionId));
        }
    }
}
