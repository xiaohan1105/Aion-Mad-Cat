using System.Xml.Serialization;

namespace AiPatternEditor.Enums
{
    public enum QuestState : int
    {
        [XmlEnum("QSTATEI_NONE")]
        None = 0,
        [XmlEnum("QSTATEI_ACQUIRED")]
        Acquired = 3,
        [XmlEnum("QSTATEI_REWARD")]
        Reward = 4,
        [XmlEnum("QSTATEI_SUCCEED")]
        Succeed = 5,
        [XmlEnum("QSTATEI_LOCKED")]
        Locked = 6
    }
}
