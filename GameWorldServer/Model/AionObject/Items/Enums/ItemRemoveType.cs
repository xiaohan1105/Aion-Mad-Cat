namespace GameWorldServer.Model.AionObject.Items.Enums
{
    public enum ItemRemoveType : byte
    {
        QuestReward = 0,
        Split = 0x04,
        Move = 0x14,
        Discard = 0x15,
        Use = 0x17,
        Sell = 0x1F,
        QuestComplete = 0x31,
        QuestStart = 0x34,
        Decompose = 0x66,
        DecomposeReRikk = 0x9B,
        Register = 0x78,
        MagicMorph = 0xB1,
    }
}
