using GameWorldServer.Model.AionObject.Enums;
using GameWorldServer.Model.AionObject.Items.Enums;
using GameWorldServer.Model.AionObject.Items.Services;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Commands.Attributes;
using GameWorldServer.Model.Commands.Enums;
using System.Linq;

namespace GameWorldServer.Model.Commands.Admin
{
    [CommandName(CommandType.Admin, "deleteitems")]
    public sealed class DeleteItemsCommand
    {
        public static void RunCommand(PlayerObject admin, string[] parameters)
        {
            var quality = (QualityType)int.Parse(parameters[1]);
            var items = admin.Inventory.Items.Where(i => i.Template.Quality == quality);
            foreach (var item in items)
            {
                ItemService.DeleteItem(admin, item.ObjectId, ItemRemoveType.Discard);
            }
        }
    }
}
