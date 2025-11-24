using System.Xml.Serialization;

namespace GameWorldServer.Model.AionObject.Enums
{
    public enum QualityType : int
    {
        /// <summary>
        /// Junk - Gray
        /// </summary>
        [XmlEnum("junk")]
        Junk = 0,
        /// <summary>
        /// Common - White
        /// </summary>
        [XmlEnum("common")]
        Common = 1,
        /// <summary>
        /// Superior - Green
        /// </summary>
        [XmlEnum("rare")]
        Rare = 2,
        /// <summary>
        /// Heroic - Blue
        /// </summary>
        [XmlEnum("legend")]
        Legendary = 3,
        /// <summary>
        /// Fabled - Yellow
        /// </summary>
        [XmlEnum("unique")]
        Unique = 4,
        /// <summary>
        /// Eternal - Orange
        /// </summary>
        [XmlEnum("epic")]
        Epic = 5,
        /// <summary>
        /// Mythic - Purple
        /// </summary>
        [XmlEnum("mythic")]
        Mythic = 6,
        /// <summary>
        /// Ancient - Red
        /// </summary>
        [XmlEnum("ancient")]
        Ancient = 7,
        /// <summary>
        /// Ancient - Red
        /// </summary>
        [XmlEnum("relic")]
        Relic = 8,
        /// <summary>
        /// Ancient - Red
        /// </summary>
        [XmlEnum("finality")]
        Finality = 9
    }
}
