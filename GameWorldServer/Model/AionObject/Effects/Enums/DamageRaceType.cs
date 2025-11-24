using System.Xml.Serialization;

namespace GameWorldServer.Model.AionObject.Effects.Enums
{
    public enum DamageRaceType : byte
    {
        None,
        [XmlEnum("_dmg_race_type_A")]
        DmgRaceTypeA,//Warrior form
        [XmlEnum("_dmg_race_type_B")]
        DmgRaceTypeB,//Assassin form
        [XmlEnum("_dmg_race_type_C")]
        DmgRaceTypeC,//Mages
        [XmlEnum("_dmg_race_type_D")]
        DmgRaceTypeD//Special form
    }
}
