using GameWorldServer.Model.AionObject.Items.Services;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Commands.Attributes;
using GameWorldServer.Model.Commands.Enums;

namespace GameWorldServer.Model.Commands.Admin
{
    [CommandName(CommandType.Admin, "setenchantcount")]
    public sealed class SetEnchantCountCommand
    {
        public static void RunCommand(PlayerObject admin, string[] parameters)
        {
            var item = admin.Inventory.GetItem(uint.Parse(parameters[1]));
            int enchantCount = int.Parse(parameters[2]);
            int authorizeCount = int.Parse(parameters[3]);

            if (enchantCount != 0)
            {
                ItemEnchantmentService.EnchantmentItem(admin, item, enchantCount);
            }
            if (authorizeCount != 0)
            {
                ItemEnchantmentService.EnchantmentItem(admin, item, authorizeCount);
            }
        }
    }
}
