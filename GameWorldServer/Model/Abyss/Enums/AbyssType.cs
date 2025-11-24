using System.Xml.Serialization;

namespace GameWorldServer.Model.Abyss.Enums
{
    public enum AbyssType
    {
        [XmlEnum("castle")]
        Castle,
        [XmlEnum("artifact")]
        Artifact,
        [XmlEnum("bossraid")]
        BossRaid
    }
}
