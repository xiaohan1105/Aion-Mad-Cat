using System.Xml.Serialization;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums
{
    public enum Race : byte
    {
        [XmlEnum("pc_light")]
        PcLight = 0,
        [XmlEnum("pc_dark")]
        PcDark = 1,
        [XmlEnum("pc_dragon")]
        Dragon = 2,
        [XmlEnum("all")]
        All,
        Npc,
        PcLightCastleDoor,
        PcDarkCastleDoor,
        DragonCastleDoor,
        GChiefLight,
        GchiefDark,
        GchiefLight,
        GChiefDragon,
        GChiefDark,
        Demihumanoid,
        Goblin,
        GChiefdark,
        TypeD,
        F6RaidBoss,
        Livingwater,
        TricoDark,
        Neut,
        LivingWater,
        TypeA,
        TypeB,
        TypeC,
        Typec,
        Orc,
        Dragonet,
        SiegeDrakan,
        GHenchmanLight,
        GHenchmanDark,
        LF5QItem,
        BattlegroundLi,
        Eventyear,
        Human,
        TypeE,
        Eventfifth01,
        Eventfifth02,
        Eventhalloween,
        BattlegroundDa,
        EventTowerLight,
        EventTowerDark,
        WorldEventDefTower,
        WorldEventBonfire,
        Lycan,
        Construct,
        Carrier,
        Drakan,
        Lizardman,
        Teleporter,
        Naga,
        Brownie,
        Krall,
        Shulack,
        Barrier,
        CastleDoorElyos,
        CastleDoorAsmodians,
        CastleBoorDrakan,
        DeityElyos,
        DeityAsmodians,
        DeityDrakan,
        Outsider,
        Ratman,
        SemiHumanoid,
        Undead,
        Beast,
        MagicalMonster,
        Elemental,
        None,
        [XmlEnum("PC")]
        PlayableAny
    }

    public static class RaceFunctions
    {
        public static int GetNameId(this Race race)
        {
            switch (race)
            {
                case Race.PcLight:
                    return 480480;
                case Race.PcDark:
                    return 480481;
                default:
                    return 0;
            }
        }
    }
}
