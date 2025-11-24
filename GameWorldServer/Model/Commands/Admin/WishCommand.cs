using GameWorldServer.Model.AionObject.Items.Services;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Commands.Attributes;
using GameWorldServer.Model.Commands.Enums;
using GameWorldServer.Model.World.Services;
using System.Text.RegularExpressions;

namespace GameWorldServer.Model.Commands.Admin
{
    [CommandName(CommandType.Admin, "wish")]
    public sealed class WishCommand
    {
        public static void RunCommand(PlayerObject admin, string[] parameters)
        {
            string command = string.Join(' ', parameters);
            if (Regex.IsMatch(command, @"^\d{9} \d+"))//Item with count
            {
                long count = long.Parse(parameters[0]);
                string itemName = parameters[1].ToLower();
                admin.SendMessage($"Item Count: {count}, Item Name: {itemName}");
                ItemService.AddNewItem(admin, itemName, count);
            }
            else if (Regex.IsMatch(command, @"\w+ \d+$"))//Item with enchantment lvl
            {
                string itemName = parameters[0].ToLower();
                byte enchantLvl = byte.Parse(parameters[1]);
                admin.SendMessage($"EnchantLvl: {enchantLvl}, Item Name: {itemName}");
                ItemService.AddNewItem(admin, itemName, 1, null, enchantLvl);
            }
            else if (Regex.IsMatch(command, @"\w+"))//Npc Spawn
            {
                SpawnService.SpawnNpc(admin, parameters[0], admin.WorldPosition.WorldId, admin.WorldPosition.Position, admin.WorldPosition.Heading, admin.WorldPosition.InstanceId);
            }
        }
    }
}
