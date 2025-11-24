using System;

namespace GameWorldServer.Model.AionObject.Items.Enums
{
    [Flags]
    public enum ItemPermission
    {
        /// <summary>
        /// Limit one
        /// </summary>
        Lore = 1,
        /// <summary>
        /// Tradeable
        /// </summary>
        CanExchange = 1 << 1,
        /// <summary>
        /// 
        /// </summary>
        CanSellToNpc = 1 << 2,
        CanStoreCharWH = 1 << 3,
        CanStoreAccountWH = 1 << 4,
        CanStoreLegionWH = 1 << 5,
        Breakable = 1 << 6,
        SoulBindRequired = 1 << 7,
        RemoveWhenLogout = 1 << 8,
        CanEnchant = 1 << 9,
        CanProcEnchant = 1 << 10,
        CanCompositeWeapon = 1 << 11,
        CanChangeSkin = 1 << 12,
        CanSplitWeapon = 1 << 13,
        Deletable = 1 << 14,
        CanDye = 1 << 15,
        CanApExtraction = 1 << 16,
        CAN_POLISH = 1 << 17,
        CAN_AMPLIFICATION = 1 << 18,
        ItemHighdeva = 1 << 19,
    }
}
