namespace GameWorldServer.Model.AionObject.Items.Enums
{
    public enum StorageType : sbyte
    {
        Cube = 0,
        Warehouse = 1,
        AccountWarehouse = 2,
        GuildWarehouse = 3,

        PetBag_6 = 30,
        PetBag_12a = 31,
        PetBag_6a = 32,
        PetBag_12 = 33,
        PetBag_18 = 34,
        PetBag_24 = 35,
        CashPetBag_12 = 36,
        CashPetBag_18 = 37,
        CashPetBag_30 = 38,
        CashPetBag_24 = 39,
        PetBag_30 = 40,
        CashPetBag_26 = 41,
        CashPetBag_32 = 42,
        CashPetBag_34 = 43,
        PetBag_28 = 44,
        PetBag_22 = 45,

        HouseStorage_01 = 60,
        HouseStorage_02 = 61,
        HouseStorage_03 = 62,
        HouseStorage_04 = 63,
        HouseStorage_05 = 64,
        HouseStorage_06 = 65,
        HouseStorage_07 = 66,
        HouseStorage_08 = 67,
        HouseStorage_09 = 68,
        HouseStorage_10 = 69,
        HouseStorage_11 = 70,
        HouseStorage_12 = 71,
        HouseStorage_13 = 72,
        HouseStorage_14 = 73,
        HouseStorage_15 = 74,
        HouseStorage_16 = 75,
        HouseStorage_17 = 76,
        HouseStorage_18 = 77,
        HouseStorage_19 = 78,
        HouseStorage_20 = 79,

        Broker = 126,
        Mailbox = 127,
    }

    public static class StorageTypeFunctions
    {
        public static bool IsCube(this StorageType type) => type == StorageType.Cube;
        public static bool IsWarehouse(this StorageType type) => type >= StorageType.Warehouse && type <= StorageType.GuildWarehouse;
        public static bool IsPetBag(this StorageType type) => type >= StorageType.PetBag_6 && type <= StorageType.PetBag_22;
        public static bool IsHouseStorage(this StorageType type) => type >= StorageType.HouseStorage_01 && type <= StorageType.HouseStorage_20;
        public static bool IsBroker(this StorageType type) => type == StorageType.Broker;
        public static bool IsMailbox(this StorageType type) => type == StorageType.Mailbox;
        public static byte GetLimit(this StorageType type)
        {
            switch (type)//TODO Repar
            {
                case StorageType.Cube:
                    return 27;
                case StorageType.Warehouse:
                    return 112;
                case StorageType.AccountWarehouse:
                    return 16;
                case StorageType.GuildWarehouse:
                    return 80;
                case StorageType.PetBag_6:
                case StorageType.PetBag_6a:
                    return 6;
                case StorageType.PetBag_12:
                case StorageType.PetBag_12a:
                case StorageType.CashPetBag_12:
                    return 12;
                case StorageType.PetBag_18:
                    return 18;
                case StorageType.PetBag_24:
                    return 24;
                case StorageType.CashPetBag_18:
                    return 18;
                case StorageType.PetBag_30:
                case StorageType.CashPetBag_30:
                    return 30;
                case StorageType.CashPetBag_24:
                    return 24;
                case StorageType.CashPetBag_26:
                    return 26;
                case StorageType.CashPetBag_32:
                    return 32;
                case StorageType.CashPetBag_34:
                    return 34;
                case StorageType.PetBag_28:
                    return 28;
                case StorageType.PetBag_22:
                    return 22;
                case StorageType.HouseStorage_01:
                case StorageType.HouseStorage_02:
                case StorageType.HouseStorage_03:
                case StorageType.HouseStorage_04:
                case StorageType.HouseStorage_05:
                case StorageType.HouseStorage_06:
                case StorageType.HouseStorage_07:
                case StorageType.HouseStorage_08:
                    return 9;
                case StorageType.HouseStorage_09:
                case StorageType.HouseStorage_10:
                case StorageType.HouseStorage_11:
                case StorageType.HouseStorage_12:
                case StorageType.HouseStorage_13:
                case StorageType.HouseStorage_14:
                    return 18;
                case StorageType.HouseStorage_15:
                case StorageType.HouseStorage_16:
                case StorageType.HouseStorage_17:
                case StorageType.HouseStorage_18:
                case StorageType.HouseStorage_19:
                    return 27;
                case StorageType.HouseStorage_20:
                    return 0;
                default:
                    return 0;
            }
        }
        public static byte GetRowLenght(this StorageType type)
        {
            switch (type)//TODO Repar
            {
                case StorageType.Cube:
                    return 9;
                case StorageType.Warehouse:
                case StorageType.AccountWarehouse:
                case StorageType.GuildWarehouse:
                    return 8;
                case StorageType.PetBag_6:
                case StorageType.PetBag_6a:
                case StorageType.PetBag_12:
                case StorageType.PetBag_12a:
                case StorageType.CashPetBag_12:
                case StorageType.PetBag_18:
                case StorageType.PetBag_24:
                case StorageType.CashPetBag_18:
                case StorageType.PetBag_30:
                case StorageType.CashPetBag_30:
                case StorageType.CashPetBag_24:
                case StorageType.CashPetBag_26:
                case StorageType.CashPetBag_32:
                case StorageType.CashPetBag_34:
                case StorageType.PetBag_28:
                case StorageType.PetBag_22:
                    return 6;
                case StorageType.HouseStorage_01:
                case StorageType.HouseStorage_02:
                case StorageType.HouseStorage_03:
                case StorageType.HouseStorage_04:
                case StorageType.HouseStorage_05:
                case StorageType.HouseStorage_06:
                case StorageType.HouseStorage_07:
                case StorageType.HouseStorage_08:
                case StorageType.HouseStorage_09:
                case StorageType.HouseStorage_10:
                case StorageType.HouseStorage_11:
                case StorageType.HouseStorage_12:
                case StorageType.HouseStorage_13:
                case StorageType.HouseStorage_14:
                case StorageType.HouseStorage_15:
                case StorageType.HouseStorage_16:
                case StorageType.HouseStorage_17:
                case StorageType.HouseStorage_18:
                case StorageType.HouseStorage_19:
                    return 9;
                case StorageType.HouseStorage_20:
                    return 0;
                default:
                    return 0;
            }
        }
    }
}
