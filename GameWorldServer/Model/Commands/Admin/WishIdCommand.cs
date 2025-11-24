using GameWorldServer.Model.AionObject.Items.Services;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Commands.Attributes;
using GameWorldServer.Model.Commands.Enums;
using System.Text.RegularExpressions;

namespace GameWorldServer.Model.Commands.Admin
{
    [CommandName(CommandType.Admin, "wishid")]
    public sealed class WishIdCommand
    {
        public static void RunCommand(PlayerObject admin, string[] parameters)
        {
            string command = string.Join(' ', parameters);
            if (Regex.IsMatch(command, @"^\d+ \d{9}"))//Count Item_id
            {
                long count = long.Parse(parameters[0]);
                count = count == 0 ? 1 : count;
                int itemId = int.Parse(parameters[1]);
                admin.SendMessage($"Item Count: {count}, Item Id: {itemId}");
                if (itemId == 182400001)
                    ItemService.AddKinah(admin, count);
                else
                    ItemService.AddNewItem(admin, itemId, count);
            }
        }
    }
}
