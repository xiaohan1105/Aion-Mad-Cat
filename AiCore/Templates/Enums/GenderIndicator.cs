using System.Xml.Serialization;

namespace AiCore.Templates.Enums
{
    public enum GenderIndicator
    {
        [XmlEnum("GENDERI_MALE")]
        GenderIMale,
        [XmlEnum("GENDERI_FEMALE")]
        GendeIFemale
    }
}
