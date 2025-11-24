namespace GameWorldServer.Model.AionObject.Items.Enums
{
    public enum ItemUpdateType : short
    {
        Charge = -2,
        EquipUnequip = -1,
        StatsChange = 0,
        IncreaseMerge = 0x01,
        IncreaseKinahMerge = 0x05,
        DecreaseSplit = 0x06,
        /// <summary>
        ///  move to other storage with split
        /// </summary>
        DecreaseSplitMove = 0x0A,
        DecreaseUse = 0x16,
        IncreaseCollect = 0x19,
        IncreaseKinahCollect = 0x1A,
        DecreaseKinahBuy = 0x1D,
        IncreaseKinahSell = 0x20,
        IncreaseKinahQuest = 0x32,
        /// <summary>
        /// craft skill learn
        /// </summary>
        DecreaseKinahLearn = 0x49,
        /// <summary>
        /// teleport or fly
        /// </summary>
        DecreaseKinahFly = 0x4B,
        /// <summary>
        /// event items, for exchange
        /// </summary>
        IncreaseCash = 0x50,
        IncreaseRepurchase = 0x51,
        /// <summary>
        /// expand cube
        /// </summary>
        DecreaseKinahCube = 0x5A,
        DecreasePetFood = 0x5E,
        IncreasePassport = 0x8A,
        /// <summary>
        /// from other storage
        /// </summary>
        Put = 0x13
    }
    public static class ItemUpdateTypeFunctions
    {
        public static ItemRemoveType GetRemoveType(this ItemUpdateType type)
        {
            switch (type)
            {
                case ItemUpdateType.DecreaseSplit:
                case ItemUpdateType.DecreaseSplitMove:
                    return ItemRemoveType.Split;
                case ItemUpdateType.DecreaseKinahBuy:
                case ItemUpdateType.DecreaseKinahLearn:
                case ItemUpdateType.DecreaseKinahFly:
                case ItemUpdateType.DecreaseKinahCube:
                    return ItemRemoveType.Sell;
                default:
                    return ItemRemoveType.Use;
            }
        }
    }
}
