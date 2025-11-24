using GameWorldServer.Model.AionObject.Items.Enums;
using GameWorldServer.Model.AionObject.Items.Services;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Commands.Attributes;
using GameWorldServer.Model.Commands.Enums;

namespace GameWorldServer.Model.Commands.Admin
{
    [CommandName(CommandType.Admin, "resetinven")]
    public sealed class ResetInvenCommand
    {
        public static void RunCommand(PlayerObject admin, string[] parameters)
        {
            foreach (var item in admin.Inventory.Items)
            {
                if(!item.Equiped)
                {
                    ItemService.DeleteItem(admin, item.ObjectId, ItemRemoveType.Discard);
                }
            }
        }
    }
}
