using System.Xml.Serialization;

namespace QuestCore.Enums
{
    public enum QuestCategory
    {
        [XmlEnum("mission")]
        Mission,
        [XmlEnum("quest")]
        Quest,
        [XmlEnum("task")]
        Task,
        [XmlEnum("faction")]
        Faction,
        [XmlEnum("event")]
        Event,
        [XmlEnum("non_count")]
        NonCount,
        [XmlEnum("seen_marker")]
        SeenMarker,
        [XmlEnum("important")]
        Important,
        [XmlEnum("significant")]
        Significant,
        [XmlEnum("public")]
        Public,
        [XmlEnum("challenge_task")]
        ChallengeTask,
        [XmlEnum("legion")]
        Legion,
        [XmlEnum("primary")]
        Primary,
        [XmlEnum("tutorial")]
        Tutorial,
        [XmlEnum("guide")]
        Guide,
        [XmlEnum("episode")]
        Episode
    }
}
