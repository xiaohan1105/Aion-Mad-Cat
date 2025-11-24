using System.Xml.Serialization;

namespace GameWorldServer.Model.CP.Enums
{
    public enum CPCategory
    {
        [XmlEnum("stat_up")]
        StatUp,
        [XmlEnum("learn_skill")]
        LearnSkill,
        [XmlEnum("enchant_skill")]
        EnchantSkill,

    }
}
