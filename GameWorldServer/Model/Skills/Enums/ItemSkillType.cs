using System.Xml.Serialization;

namespace GameWorldServer.Model.Skills.Enums
{
    public enum ItemSkillType
    {
        None,
        [XmlEnum("base")]
        Base,
        [XmlEnum("skin")]
        Skin,
        [XmlEnum("enchant")]
        Enchant,
    }
}
