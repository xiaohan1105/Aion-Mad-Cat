using GameWorldServer.Data;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using GameWorldServer.Model.Rankings.Abyss.Templates;
using System.Xml.Serialization;

namespace GameWorldServer.Model.Rankings.Abyss.Enums
{
    public enum AbyssRankType : int
    {
        [XmlEnum("18")]
        ArmyGovernor = 18,
        [XmlEnum("17")]
        ArmyCommander = 17,
        [XmlEnum("16")]
        ArmyGreatGeneral = 16,
        [XmlEnum("15")]
        ArmyGeneral = 15,
        [XmlEnum("14")]
        Army5StarOfficer = 14,
        [XmlEnum("13")]
        Army4StarOfficer = 13,
        [XmlEnum("12")]
        Army3StarOfficer = 12,
        [XmlEnum("11")]
        Army2StarOfficer = 11,
        [XmlEnum("10")]
        Army1StarOfficer = 10,
        [XmlEnum("9")]
        SoldierRank1 = 9,
        [XmlEnum("8")]
        SoldierRank2 = 8,
        [XmlEnum("7")]
        SoldierRank3 = 7,
        [XmlEnum("6")]
        SoldierRank4 = 6,
        [XmlEnum("5")]
        SoldierRank5 = 5,
        [XmlEnum("4")]
        SoldierRank6 = 4,
        [XmlEnum("3")]
        SoldierRank7 = 3,
        [XmlEnum("2")]
        SoldierRank8 = 2,
        [XmlEnum("1")]
        SoldierRank9 = 1,
        [XmlEnum("0")]
        None = 0,



    }
    public static class AbyssRankTypeFunctions
    {
        public static AbyssRankTemplate GetTemplate(this AbyssRankType type, Race race) => DataManager.Instance.AbyssRanks.GetAbyssRankTemplate(type, race);
    }
}
