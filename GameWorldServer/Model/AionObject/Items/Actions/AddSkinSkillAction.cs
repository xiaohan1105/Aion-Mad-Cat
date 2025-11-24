using GameWorldServer.Model.AionObject.Items.Enums;
using GameWorldServer.Model.AionObject.Items.Services;
using GameWorldServer.Model.Skills.Services;

namespace GameWorldServer.Model.AionObject.Items.Actions
{
    public class AddSkinSkillAction : AItemAction
    {
        public override bool CanAction(ItemUseEnv itemUseEnv)
        {
            return true;
        }
        public override void Action(ItemUseEnv itemUseEnv)
        {
            ItemService.DeleteItem(itemUseEnv.Player, itemUseEnv.UsingItem.ObjectId, ItemRemoveType.Use);
            SkillService.AddSkinSkills(itemUseEnv.Player, itemUseEnv.UsingItem);
        }
    }
}
