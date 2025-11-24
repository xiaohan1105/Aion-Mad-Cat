using System.Xml.Serialization;

namespace GameWorldServer.Model.Abyss.Enums
{
    public enum AbyssNpcType
    {
        None,
        [XmlEnum("boss")]
        Boss,
        [XmlEnum("artifact")]
        Artifact,
        [XmlEnum("guard")]
        Guard,
        [XmlEnum("shieldNPC_on")]
        ShieldNpcOn,
        [XmlEnum("shieldNPC_off")]
        ShieldNpcOff,
        [XmlEnum("door")]
        Door,
        [XmlEnum("doorrepair")]
        Doorrepair,
        [XmlEnum("etc")]
        Etc,
        [XmlEnum("defender")]
        Defender,
        [XmlEnum("raid")]
        Raid,
        [XmlEnum("Teleporter")]
        Teleporter,
        [XmlEnum("artifact_effect_core")]
        ArtifactEffectCore,
    }
}
