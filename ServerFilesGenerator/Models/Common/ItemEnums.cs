using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace ServerFilesGenerator.Models.Common
{
    [XmlType(AnonymousType = true)]
    public enum WeaponType
    {
        [XmlEnum("1h_dagger")]
        Dagger,
        [XmlEnum("1h_mace")]
        Mace,
        [XmlEnum("1h_sword")]
        Sword,
        [XmlEnum("1h_toolhoe")]
        Toolhoe,
        [XmlEnum("2h_book")]
        Book,
        [XmlEnum("2h_orb")]
        Orb,
        [XmlEnum("2h_polearm")]
        Polearm,
        [XmlEnum("2h_staff")]
        Staff,
        [XmlEnum("2h_sword")]
        Sword2H,
        [XmlEnum("2h_toolpick")]
        Toolpick,
        [XmlEnum("2h_toolrod")]
        Toolrod,
        [XmlEnum("bow")]
        Bow,
        [XmlEnum("1h_gun")]
        Revorver,
        [XmlEnum("2h_cannon")]
        Cannon,
        [XmlEnum("2h_harp")]
        Harp,
        [XmlEnum("2h_keyblade")]
        KeyBlade,
        [XmlEnum("Dh_sword")]
        DhSword,
        [XmlEnum("Dh_Gauntlet")]
        DhGauntlet,
        [XmlEnum("2h_Wand")]
        Wand,
        [XmlEnum("Dh_magichand")]
        DhMagichand,
        [XmlEnum("noweapon")]
        NoWeapon
    }

    [XmlType(AnonymousType = true)]
    public enum ArmorType
    {
        None = 0,
        [XmlEnum("robe")]
        Robe,
        [XmlEnum("clothes")]
        Cloth,
        [XmlEnum("leather")]
        Leather,
        [XmlEnum("plate")]
        Plate,
        [XmlEnum("no_armor")]
        NoArmor,
        [XmlEnum("chain")]
        Chain
    }

    [XmlType(AnonymousType = true)]
    public enum ItemQuality
    {
        [XmlEnum("Common")]
        Common = 0,
        [XmlEnum("Rare")]
        Rare,
        [XmlEnum("Unique")]
        Unique,
        [XmlEnum("Legend")]
        Legendary,
        [XmlEnum("Mythic")]
        Mythic,
        [XmlEnum("ancient")]
        Ancient,
        [XmlEnum("Epic")]
        Epic,
        [XmlEnum("Junk")]
        Junk,
        common = Common,
        rare = Rare,
        unique = Unique,
        legend = Legendary,
        mythic = Mythic,
        epic = Epic,
        junk = Junk
    }

    [XmlType(AnonymousType = true)]
    public enum BonusApplyCondition
    {
        [XmlEnum("none")]
        None = 0,
        [XmlEnum("equip")]
        OnEquip,
        [XmlEnum("inventory")]
        OnInventory
    }

    [XmlType(AnonymousType = true)]
    public enum ItemType
    {
        [XmlEnum("normal")]
        Normal = 0,
        [XmlEnum("abyss")]
        Abyssal,
        [XmlEnum("draconic")]
        Draconic,
        [XmlEnum("devanion")]
        Daevanion,
        [XmlEnum("legend")]
        Legend
    }

    [Flags]
    [XmlType(AnonymousType = true)]
    public enum EquipmentSlot : long
    {
        [XmlEnum("none")]
        None = 0,
        [XmlEnum("main")]
        MainHand = 1,
        [XmlEnum("sub")]
        SubHand = 1L << 1,
        [XmlEnum("main_or_sub")]
        EitherHand = MainHand | SubHand,
        [XmlEnum("head")]
        Head = 1 << 2,
        [XmlEnum("torso")]
        Torso = 1 << 3,
        [XmlEnum("glove")]
        Hands = 1 << 4,
        [XmlEnum("foot")]
        Foot = 1 << 5,
        EarLeft = 1 << 6,
        EarRight = 1 << 7,
        FingerLeft = 1 << 8,
        FingerRight = 1 << 9,
        [XmlEnum("right_or_left_ear")]
        EitherEar = EarLeft | EarRight,
        [XmlEnum("right_or_left_finger")]
        EitherFinger = FingerLeft | FingerRight,
        [XmlEnum("neck")]
        Neck = 1 << 10,
        [XmlEnum("shoulder")]
        Shoulders = 1 << 11,
        [XmlEnum("leg")]
        Legs = 1 << 12,
        BatteryLeft = 1 << 13,
        BatteryRight = 1 << 14,
        [XmlEnum("right_or_left_battery")]
        EitherBattery = BatteryLeft | BatteryRight,
        [XmlEnum("wing")]
        Wings = 1 << 15,
        [XmlEnum("waist")]
        Waist = 1 << 16,
        OffMain = 1 << 17,
        OffSub = 1 << 18,
        [XmlEnum("t_shirt")]
        Plume = 1 << 19,
        [XmlEnum("bracelet")]
        Bracelet = 1 << 21,
        MainOrSub = MainHand | SubHand,
        MainOffOrSubOff = OffMain | OffSub,
        ArmorsWithoutHelmet = Torso | Hands | Foot | Shoulders | Legs,
        Accessory = Waist | Neck | EitherEar | EitherFinger | Plume | Bracelet
    }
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
    }
}
