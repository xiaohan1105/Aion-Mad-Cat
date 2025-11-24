using System.Xml.Serialization;

namespace GameWorldServer.Model.AionObject.Effects.Enums
{
    enum SkillCooltimeResetType
    {
        None,
        [XmlEnum("Delay_ID")]
        DelayId,
        [XmlEnum("Delay_Id_Range")]
        DelayIdRange
    }
}
