using System.Xml.Serialization;

namespace AiPatternEditor.Aion.Enums
{
    public enum SpawnLocationType
    {
        [XmlEnum("SPAWN_LOCATION_RELATIVE")]
        SpawnLocationRelative,
        [XmlEnum("SPAWN_LOCATION_MY_POINT")]
        SpawnLocationMyPoint,
        [XmlEnum("SPAWN_LOCATION_WAY_POINT_START")]
        SpawnLocationWayPointStart,
        [XmlEnum("SPAWN_LOCATION_ABSOLUTE")]
        SpawnLocationAbsolute
    }
}
