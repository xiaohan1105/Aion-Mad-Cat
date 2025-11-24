using System.Xml.Serialization;

namespace GameWorldServer.Model.Skills.Enums
{
    public enum ChangeStance
    {
        None = 0,
        [XmlEnum("stance1")]
        Stance1 = 1,
        [XmlEnum("stance2")]
        Stance2 = 2
    }
}
