using System.Xml.Serialization;

namespace GameWorldServer.Model.Skills.Enums
{




    public enum ActivationAttribute : byte
    {
        Passive = 0,
        Active,
        Charge,
        Toggle,
        Maintain,
        Provoked
    }

    public enum SkillTargetSlot : byte
    {
        [XmlEnum("buff")]
        Buff = 0,
        [XmlEnum("debuff")]
        Debuff = 1,
        [XmlEnum("chant")]
        Chant = 2,
        [XmlEnum("special")]
        Special = 3,
        [XmlEnum("special2")]
        Special2 = 4,
        [XmlEnum("boost")]
        Boost = 5,
        [XmlEnum("noshow")]
        NoShow = 6,
        [XmlEnum("none")]
        None = 7,
    }

    public enum SelfFlyingRestriction
    {
        Ground,
        Fly,
        All
    }

    public enum FirstTarget : byte
    {
        Me = 0,
        Target,
        TargetOrMe,
        Point,
        MyPet,
        Target_MyParty_NonVisible,
    }

    public enum TargetRelationRestriction
    {
        None,//Nincs
        All,
        Friend,//Van
        Enemy,//Van
        Neutral,//Nincs
        Friend_neutral,//Nincs
        Enemy_neutral,//Nincs
        MyParty,//Van
        MyAlliance,//Van
        MyGuild//van
    }

    public enum TargetRangeAreaType
    {
        NoRange,
        FireBall,
        LightningBolt,
        Firestorm
    }

    public enum TargetRangeDir
    {
        Front = 0,
        Back = 1
    }

    public enum SkillEffectTargetType : byte
    {
        Target_Only,
    }

    public enum SkillEffectHopType : byte
    {
        Damage,
        SkillLv,
    }
    public enum SkillCostParameter
    {
        HP,
        HP_Ratio,
        MP,
        MP_Ratio,
        DP
    }
    public enum LeftWeaponType
    {
        None = 1,
        Dual = 2,
        Shield = 3
    }
    public enum PlayerSkillType : byte
    {
        Normal = 0,
        Stigma = 1,
        Item = 2,
        Vision = 3,
        Abyss = 4
    }
}
