using System.Xml.Serialization;

namespace AiPatternEditor.Aion.Enums
{
    public enum IntvarIndicator : int
    {
        [XmlEnum("INTVARI_FIRST")]
        INTVARI_FIRST,
        [XmlEnum("INTVARI_SECOND")]
        INTVARI_SECOND,
        [XmlEnum("INTVARI_THIRD")]
        INTVARI_THIRD,
        [XmlEnum("INTVARI_FOURTH")]
        INTVARI_FOURTH
    }
}
