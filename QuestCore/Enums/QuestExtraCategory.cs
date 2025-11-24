using System.Xml.Serialization;

namespace QuestCore.Enums
{
    public enum  QuestExtraCategory
    {
        None,
        [XmlEnum("coin_quest")]
        CoinQuest,
        [XmlEnum("draconic_recipe_quest")]
        DraconicRecipeQuest,
        [XmlEnum("gold_quest")]
        GoldQuest,
        [XmlEnum("devanion_quest")]
        DevanionQuest
    }
}
