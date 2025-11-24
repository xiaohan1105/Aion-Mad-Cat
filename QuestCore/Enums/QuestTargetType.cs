using System.Xml.Serialization;

namespace QuestCore.Enums
{
    public enum QuestTargetType
    {
        [XmlEnum("general")]
        General,
        [XmlEnum("party")]
        Party,
        /// <summary>
        /// Alliance
        /// </summary>
        [XmlEnum("force")]
        Force,
        [XmlEnum("union")]
        Union,
        [XmlEnum("battlegroup")]
        Battlegroup,
        [XmlEnum("guild")]
        Guild,
        [XmlEnum("race")]
        Race,
        [XmlEnum("area")]
        Area
    }
}
