using System.Linq;
using System.Xml.Serialization;

namespace QuestCore.Enums
{
    public enum QuestDropType
    {
        [XmlEnum("0")]
        OnlyOne = 0,
        [XmlEnum("1")]
        EachPartyMember = 1,
        [XmlEnum("2")]
        EachAllianceMember = 2
    }
}
