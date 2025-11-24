using System.Xml.Serialization;

namespace GameWorldServer.Model.Luna.Enums
{
    public enum LuneRecipeGroup
    {
        [XmlEnum("Normal_today")]
        NormalToday,
        [XmlEnum("S6_weapon")]
        S6_Weapon,
        [XmlEnum("S6_torso")]
        S6_Torso,
        [XmlEnum("S6_pants")]
        S6_Pants,
        [XmlEnum("S6_shoulder")]
        S6_Shoulder,
        [XmlEnum("S6_glove")]
        S6_Glove,
        [XmlEnum("S6_shoes")]
        S6_Shoes,
        [XmlEnum("T100")]
        T100,
        [XmlEnum("Title")]
        Title,
        [XmlEnum("candy")]
        Candy,
    }
}
