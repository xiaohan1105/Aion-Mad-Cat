using System.Xml.Serialization;

namespace AiPatternEditor.Aion.Enums
{
    public enum SpawnId : int
    {
        [XmlEnum("SPAWN_ID_NONE")]
        SpawnIdNone,
        [XmlEnum("SPAWN_ID_1")]
        SpawnId_1,
        [XmlEnum("SPAWN_ID_2")]
        SpawnId_2,
        [XmlEnum("SPAWN_ID_3")]
        SpawnId_3,
        [XmlEnum("SPAWN_ID_4")]
        SpawnId_4,
        [XmlEnum("SPAWN_ID_5")]
        SpawnId_5,
        [XmlEnum("SPAWN_ID_6")]
        SpawnId_6
    }
}
