using GameWorldServer.Model.Broker.Filters;
using System;

namespace GameWorldServer.Model.Broker.Enums
{
    public enum BrokerItemMask
    {
        All = 0,
        #region Weapons FINE
        Weapons = 9010,

        WeaponSword = 1000,
        WeaponMace = 1001,
        WeaponDagger = 1002,
        WeaponOrb = 1005,
        WeaponBook = 1006,
        WeaponSword2H = 1009,
        WeaponPolearm = 1013,
        WeaponStaff = 1015,
        WeaponBow = 1017,
        WeaponRevorver = 1018,
        WeaponCannon = 1019,
        WeaponKeyBlade = 1020,
        WeaponHarp = 1021,
        #endregion
        #region Armors FINE
        Armors = 9020,

        ArmorCloth = 8010,
        ArmorClothTorso = 1100,
        ArmorClothHands = 1110,
        ArmorClothShoulders = 1120,
        ArmorClothLegs = 1130,
        ArmorClothFoot = 1140,

        ArmorRobe = 8020,
        ArmorRobeTorso = 1101,
        ArmorRobeHands = 1111,
        ArmorRobeShoulders = 1121,
        ArmorRobeLegs = 1131,
        ArmorRobeFoot = 1141,

        ArmorLeather = 8030,
        ArmorLeatherTorso = 1103,
        ArmorLeatherHands = 1113,
        ArmorLeatherShoulders = 1123,
        ArmorLeatherLegs = 1133,
        ArmorLeatherFoot = 1143,

        ArmorPlate = 8050,
        ArmorPlateTorso = 1106,
        ArmorPlateHands = 1116,
        ArmorPlateShoulders = 1126,
        ArmorPlateLegs = 1136,
        ArmorPlateFoot = 1146,

        ArmorShield = 1150,
        #endregion
        Wings = 1870,//FINE
        #region Accessories FINE
        Accessories = 9030,
        AccessoryEar = 1200,
        AccessoryNeck = 1210,
        AccessoryFinger = 1220,
        AccessoryWaist = 1230,
        AccessoryHead = 7030,//1250-1253
        Plume = 1871,
        Bracelet = 1872,
        #endregion
        #region Skills FINE
        SkillRelated = 9040,
        #region Stigma
        SkillRelatedStigma = 1400,

        SkillRelatedStigmaFighter = 6010,
        SkillRelatedStigmaKnight = 6011,
        SkillRelatedStigmaAssassin = 6012,
        SkillRelatedStigmaRanger = 6013,
        SkillRelatedStigmaWizard = 6014,
        SkillRelatedStigmaElementalist = 6015,
        SkillRelatedStigmaPriest = 6016,
        SkillRelatedStigmaChanter = 6017,
        SkillRelatedStigmaGunner = 6018,
        SkillRelatedStigmaBard = 6019,
        SkillRelatedStigmaRider = 6048,
        #endregion
        #region Manual
        SkillRelatedManual = 1695,

        SkillRelatedManualFighter = 6020,//todo
        SkillRelatedManualKnight = 6021,
        SkillRelatedManualAssassin = 6022,
        SkillRelatedManualRanger = 6023,
        SkillRelatedManualWizard = 6024,
        SkillRelatedManualElementalist = 6025,
        SkillRelatedManualPriest = 6026,
        SkillRelatedManualChanter = 6027,
        SkillRelatedManualGunner = 6028,
        SkillRelatedManualBard = 6029,
        SkillRelatedManualRider = 6049,
        #endregion
        #endregion
        #region House FINE
        HomeDecor = 9070,
        HomeDecorOurDoor = 1710,
        HomeDecorInDoor = 1711,
        #endregion
        #region Furniture FINE
        Furniture = 9080,
        FurnitureInDoor = 8070,
        FurnitureInDoorWallMounted = 1700,
        FurnitureInDoorFreeStanding = 1701,
        FurnitureInDoorRugs = 1702,
        FurnitureOutDoor = 1703,
        FurnitureInDoorOutDoor = 1704,
        #endregion
        #region Craft FINE
        Craft = 9050,
        CraftMaterials = 1520,
        CraftMaterialsCollection = 6030,
        CraftMaterialsGain = 6031,
        CraftMaterialsParts = 6032,
        CraftDesign = 1522,
        CraftDesignWeaponsmith = 6040,
        CraftDesignArmorsmith = 6041,
        CraftDesignTailoring = 6042,
        CraftDesignHandiwork = 6043,
        CraftDesignAlchemy = 6044,
        CraftDesignCooking = 6045,
        CraftDesignMenuisier = 6046,
        CraftEstima = 1873,
        #endregion
        #region Consumables FINE
        Consumables = 9060,//+
        ConsumablesFood = 1600,//+
        ConsumablesPotion = 1620,//+
        ConsumablesScroll = 7060,//+
        ConsumablesModify = 8060,//+
        ConsumablesModifyEnchanmentStone = 1660,//+
        ConsumablesModifyManastone = 1670,//+
        ConsumablesModifyGodstone = 1680,//+
        ConsumablesModifyDye = 7061,//+
        ConsumablesModifyPaint = 7064,//+
        ConsumablesModifyTempering = 7065,//+
        ConsumablesModifyIdian = 7066,//+
        ConsumablesModifySacredWater = 7067,//+
        ConsumablesOther = 7062,//+
        ConsumablesModifyOther = 7063,//+
        #endregion
        Other = 7070//FINE
    }
    public static class BrokerItemMaskFunctions
    {
        public static Type GetFilterType(this BrokerItemMask mask)
        {
            switch (mask)
            {
                case BrokerItemMask.All:
                    return typeof(AllItemFilter);
                case BrokerItemMask.Weapons:
                case BrokerItemMask.WeaponSword:
                case BrokerItemMask.WeaponMace:
                case BrokerItemMask.WeaponDagger:
                case BrokerItemMask.WeaponOrb:
                case BrokerItemMask.WeaponBook:
                case BrokerItemMask.WeaponSword2H:
                case BrokerItemMask.WeaponPolearm:
                case BrokerItemMask.WeaponStaff:
                case BrokerItemMask.WeaponBow:
                case BrokerItemMask.WeaponRevorver:
                case BrokerItemMask.WeaponCannon:
                case BrokerItemMask.WeaponKeyBlade:
                case BrokerItemMask.WeaponHarp:
                    return typeof(WeaponItemFilter);
                case BrokerItemMask.Armors:
                case BrokerItemMask.ArmorCloth:
                case BrokerItemMask.ArmorClothTorso:
                case BrokerItemMask.ArmorClothHands:
                case BrokerItemMask.ArmorClothShoulders:
                case BrokerItemMask.ArmorClothLegs:
                case BrokerItemMask.ArmorClothFoot:
                case BrokerItemMask.ArmorRobe:
                case BrokerItemMask.ArmorRobeTorso:
                case BrokerItemMask.ArmorRobeHands:
                case BrokerItemMask.ArmorRobeShoulders:
                case BrokerItemMask.ArmorRobeLegs:
                case BrokerItemMask.ArmorRobeFoot:
                case BrokerItemMask.ArmorLeather:
                case BrokerItemMask.ArmorLeatherTorso:
                case BrokerItemMask.ArmorLeatherHands:
                case BrokerItemMask.ArmorLeatherShoulders:
                case BrokerItemMask.ArmorLeatherLegs:
                case BrokerItemMask.ArmorLeatherFoot:
                case BrokerItemMask.ArmorPlate:
                case BrokerItemMask.ArmorPlateTorso:
                case BrokerItemMask.ArmorPlateHands:
                case BrokerItemMask.ArmorPlateShoulders:
                case BrokerItemMask.ArmorPlateLegs:
                case BrokerItemMask.ArmorPlateFoot:
                case BrokerItemMask.ArmorShield:
                    return typeof(ArmorItemFilter);
                case BrokerItemMask.Wings:
                    return typeof(WingItemFilter);
                case BrokerItemMask.Accessories:
                case BrokerItemMask.AccessoryEar:
                case BrokerItemMask.AccessoryNeck:
                case BrokerItemMask.AccessoryFinger:
                case BrokerItemMask.AccessoryWaist:
                case BrokerItemMask.AccessoryHead:
                case BrokerItemMask.Plume:
                case BrokerItemMask.Bracelet:
                    return typeof(AccessoryItemFilter);
                case BrokerItemMask.SkillRelated:
                case BrokerItemMask.SkillRelatedStigma:
                case BrokerItemMask.SkillRelatedStigmaFighter:
                case BrokerItemMask.SkillRelatedStigmaKnight:
                case BrokerItemMask.SkillRelatedStigmaAssassin:
                case BrokerItemMask.SkillRelatedStigmaRanger:
                case BrokerItemMask.SkillRelatedStigmaWizard:
                case BrokerItemMask.SkillRelatedStigmaElementalist:
                case BrokerItemMask.SkillRelatedStigmaPriest:
                case BrokerItemMask.SkillRelatedStigmaChanter:
                case BrokerItemMask.SkillRelatedStigmaBard:
                case BrokerItemMask.SkillRelatedStigmaGunner:
                case BrokerItemMask.SkillRelatedStigmaRider:
                case BrokerItemMask.SkillRelatedManual:
                case BrokerItemMask.SkillRelatedManualFighter:
                case BrokerItemMask.SkillRelatedManualKnight:
                case BrokerItemMask.SkillRelatedManualAssassin:
                case BrokerItemMask.SkillRelatedManualRanger:
                case BrokerItemMask.SkillRelatedManualWizard:
                case BrokerItemMask.SkillRelatedManualElementalist:
                case BrokerItemMask.SkillRelatedManualPriest:
                case BrokerItemMask.SkillRelatedManualChanter:
                case BrokerItemMask.SkillRelatedManualBard:
                case BrokerItemMask.SkillRelatedManualGunner:
                case BrokerItemMask.SkillRelatedManualRider:
                    return typeof(SkillItemFilter);
                case BrokerItemMask.HomeDecor:
                case BrokerItemMask.HomeDecorOurDoor:
                case BrokerItemMask.HomeDecorInDoor:
                    return typeof(HomeItemFilter);
                case BrokerItemMask.Furniture:
                case BrokerItemMask.FurnitureInDoor:
                case BrokerItemMask.FurnitureInDoorWallMounted:
                case BrokerItemMask.FurnitureInDoorFreeStanding:
                case BrokerItemMask.FurnitureInDoorRugs:
                case BrokerItemMask.FurnitureOutDoor:
                case BrokerItemMask.FurnitureInDoorOutDoor:
                    return typeof(FurnitureItemFilter);
                case BrokerItemMask.Craft:
                case BrokerItemMask.CraftMaterials:
                case BrokerItemMask.CraftMaterialsCollection:
                case BrokerItemMask.CraftMaterialsGain:
                case BrokerItemMask.CraftMaterialsParts:
                case BrokerItemMask.CraftDesign:
                case BrokerItemMask.CraftDesignWeaponsmith:
                case BrokerItemMask.CraftDesignArmorsmith:
                case BrokerItemMask.CraftDesignTailoring:
                case BrokerItemMask.CraftDesignHandiwork:
                case BrokerItemMask.CraftDesignAlchemy:
                case BrokerItemMask.CraftDesignCooking:
                case BrokerItemMask.CraftDesignMenuisier:
                case BrokerItemMask.CraftEstima:
                    return typeof(CraftItemFilter);
                case BrokerItemMask.Consumables:
                case BrokerItemMask.ConsumablesFood:
                case BrokerItemMask.ConsumablesPotion:
                case BrokerItemMask.ConsumablesScroll:
                case BrokerItemMask.ConsumablesModify:
                case BrokerItemMask.ConsumablesModifyEnchanmentStone:
                case BrokerItemMask.ConsumablesModifyManastone:
                case BrokerItemMask.ConsumablesModifyGodstone:
                case BrokerItemMask.ConsumablesModifyDye:
                case BrokerItemMask.ConsumablesModifyTempering:
                case BrokerItemMask.ConsumablesModifySacredWater:
                case BrokerItemMask.ConsumablesModifyPaint:
                case BrokerItemMask.ConsumablesModifyIdian:
                case BrokerItemMask.ConsumablesOther:
                case BrokerItemMask.ConsumablesModifyOther:
                    return typeof(ConsumablesItemFilter);
                default:
                    return typeof(OtherItemFilter);
            }
        }
        public static bool IsMainGroup(this BrokerItemMask mask)
        {
            switch (mask)
            {
                case BrokerItemMask.All:
                case BrokerItemMask.Weapons:
                case BrokerItemMask.Armors:
                case BrokerItemMask.Wings:
                case BrokerItemMask.Accessories:
                case BrokerItemMask.SkillRelated:
                case BrokerItemMask.HomeDecor:
                case BrokerItemMask.Furniture:
                case BrokerItemMask.Craft:
                case BrokerItemMask.Consumables:
                case BrokerItemMask.Other:
                    return true;
                default:
                    return false;
            }
        }
    }
}
