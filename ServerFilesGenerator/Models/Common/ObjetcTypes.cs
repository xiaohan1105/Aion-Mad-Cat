using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Xml.Serialization;

namespace ServerFilesGenerator.Models.Common
{
    public static class StatConverter
    {
        public static Stat GetStat(string name)
        {
            switch (name)
            {
                case "ElementalDefendWater":
                    return Stat.EdWater;
                case "ElementalDefendAir":
                    return Stat.EdAir;
                case "ElementalDefendEarth":
                    return Stat.EdEarth;
                case "ElementalDefendFire":
                    return Stat.EdFire;
                case "Magical_Resist":
                    return Stat.MagicalResist;
                case "Defrom_Arp":
                    return Stat.Deform_Arp;
                default:
                    Debug.WriteLine($"Not found: {name}");
                    return Stat.None;
            }
        }
    }

    public enum Stat : short
    {
        None = 0,
        AllResist,
        AllPara,
        StrVit,
        KnoWil,
        AgiDex,
        Str,
        Vit,
        Agi,
        Dex,
        Kno,
        Wil,
        EdWater,
        EdAir,
        EdEarth,
        EdFire,
        EdLight,
        EdDark,
        MaxHp,
        HpRegen,
        MaxMp,
        MpRegen,
        MaxDp,
        MaxFp,
        FpRegen,
        PhyAttack,
        PhysicalDefend,
        MagicalAttack,
        MagicalResist,
        AttackDelay,
        HitAccuracy,
        Dodge,
        Parry,
        Block,
        Critical,
        HitCount,
        Speed,
        FlySpeed,
        AttackRange,
        MaxCarryWeight,
        MagicalCritical,
        Concentration,
        Cancel_Level,
        ArPoison,
        ArBleed,
        ArParalyze,
        ArSleep,
        ArRoot,
        ArBlind,
        ArCharm,
        ArDisease,
        ArSilence,
        ArFear,
        ArCurse,
        ArConfuse,
        ArStun,
        ArPerification,
        ArStumble,
        ArStagger,
        ArOpenAreial,
        ArSnare,
        ArSlow,
        ArSpin,
        ArBind,
        ArDeform,
        ArPulled,
        ArNoFly,
        ArSimpleRoot,
        ArAll,
        Poison_Arp,
        Bleed_Arp,
        Paralyze_Arp,
        Sleep_Arp,
        Root_Arp,
        Blind_Arp,
        Charm_Arp,
        Disease_Arp,
        Silence_Arp,
        Fear_Arp,
        Curse_Arp,
        Confuse_Arp,
        Stun_Arp,
        Perification_Arp,
        Stumble_Arp,
        Stagger_Arp,
        OpenAreial_Arp,
        Snare_Arp,
        Slow_Arp,
        Spin_Arp,
        Bind_Arp,
        Deform_Arp,
        Pulled_Arp,
        SimpleRoot_Arp,
        NoFly_Arp,
        All_Arp,
        ArStunLike,
        ArPhysicalAb,
        ArMentalAb,
        ActiveDefend,
        PMDefend,
        PMAttack,
        StrAgiKno,
        VitDexWil,
        AllSpeed,
        MagicalSkillBoost,
        MagicalHitAccuracy,
        PvPAttackRatio,
        PvPDefendRatio,
        BoostCastingTime,
        BoostHate,
        HealSkillBoost,
        PvPAttackRatio_Physical,
        PvPDefendRatio_Physical,
        PvPAttackRatio_Magical,
        PvPDefendRatio_Magical,
        PhysicalCriticalReduceRate,
        MagicalCriticalReduceRate,
        PhysicalCriticalDamageReduce,
        MagicalCriticalDamageReduce,
        PvEAttackRatio,
        PvEDefendRatio,
        PvEAttackRatio_Physical,
        PvEDefendRatio_Physical,
        PvEAttackRatio_Magical,
        PvEDefendRatio_Magical,
        MagicalDefend,
        MagicalSkillBoostResist,
        PMDefend_New,
        AllDefend,
        BoostChargeTime,
        HiddenPvPAttackRatio,
        HiddenPvPDefendRatio,
        HiddenPvPAttackRatio_Physical,
        HiddenPvPDefendRatio_Physical,
        HiddenPvPAttackRatio_Magical,
        HiddenPvPDefendRatio_Magical,
        ProcReduceRate,
        HiddenProcReduceRate,
        PvPHitAccuracy,
        PvPDodge,
        PvPParry,
        PvPBlock,
        PvPMagicalHitAccuracy,
        PvPMagicalResist,
        HiddenPvPHitAccuracy,
        HiddenPvPDodge,
        HiddenPvPParry,
        HiddenPvPBlock,
        HiddenPvPMagicalHitAccuracy,
        HiddenPvPMagicalResist,
        BlockPenetration,
        HiddenBlockPenetration,
        MpHealSkillBoost,
        StatRatio,
        HStr,
        HVit,
        HDex,
        HAgi,
        HKno,
        HWil,
        FlyBoost_Speed,
        PhysicalPowerBoost,
        PhysicalPowerBoostResist,
        MagicalPowerBoost,
        MagicalPowerBoostResist,
        PvPPowerBoost,
        PvPPowerBoostResist,
        PvEPowerBoost,
        PvEPowerBoostResist,
        PhysicalCriticalDamageBoost,
        MagicalCriticalDamageBoost,
        SkillLevel,
        HiddenPvEAttackRatio,
        HiddenPvEDefendRatio,
        HiddenPvEAttackRatio_Physical,
        HiddenPvEDefendRatio_Physical,
        HiddenPvEAttackRatio_Magical,
        HiddenPvEDefendRatio_Magical
    }

    public enum AccountPassKeyResponse : byte
    {
        NewKey = 0,
        EditKey = 2,
        InputKey = 3
    }
    public enum AccountPassKeyType : byte
    {
        NewKeyDialog = 0,
        InputKeyDialog = 1,
        MessageDialog = 2
    }

    [XmlType(AnonymousType = true)]
    public enum AttackType
    {
        [XmlEnum("physical")]
        Physical,
        [XmlEnum("magical")]
        Magical,
        [XmlEnum("magical_fire")]
        MagicalFire,
        [XmlEnum("magical_water")]
        MagicalWater,
        [XmlEnum("magical_earth")]
        MagicalEarth,
        [XmlEnum("magical_wind")]
        MagicalWind,
    }

    [XmlType(AnonymousType = true)]
    public enum XmlBoolean : byte
    {
        [XmlEnum("FALSE")]
        FALSE = 0,
        [XmlEnum("TRUE")]
        TRUE = 1
    }

    [XmlType(AnonymousType = true)]
    public enum StigmaType
    {
        [XmlEnum("Enhanced1")]
        Enhanced1,
        [XmlEnum("Enhanced2")]
        Enhanced2
    }

    [XmlType(AnonymousType = true)]
    public enum SubEnchantMaterialEffectType
    {
        Probability = 0,
        [XmlEnum("cash_option_prob")]
        CashOptionProbability
    }

    [XmlType(AnonymousType = true)]
    public enum EffectType
    {
        [XmlEnum("HolyOffenseProvokerEffect")]
        HolyOffenseProvoker,
    }

    public enum StorageDisplayType
    {
        None = 1,
        Drop = 17,
        NewItem = 25
    }

    public enum MovementType : byte
    {
        ElevatorJump = 208,
        ElevatorMove = 240,
        ElevatorStand = 24,
        ElevatorOn = 16,
        GlideDown = 196,
        GlideMoveStart = 228,
        GlideMove = 164,
        GlideUp = 132,
        StartKeyboard = 192,
        StartMouse = 224,
        Stop = 0,
        ValidationElevator = 144,
        ValidationJump = 8,
        ValidationJumpInMove = 72,
        ValidationKeyboard = 128,
        ValidationMouse = 160,
    }

    public enum PublicMessageType
    {
        Regular = 0,
        Shout = 3,
        Whisper = 4,
        Group = 5,
        Alliance = 6,
        GroupLeader = 7,
        Legion = 10,
        SystemYellow = 0x19,
        SystemWhite = 0x20,
        SystemAlert = 0x22
    }

    public enum ItemError : byte
    {
        None = 0,
        NoSpaceLeft,
    }

    public enum SkillType : byte
    {
        Physical = 0,
        Magical,
    }

    public enum SkillSubType : byte
    {
        None = 0,
        none = None,
        Attack,
        attack = Attack,
        Buff,
        buff = Buff,
        Chant,
        Debuff,
        debuff = Debuff,
        Heal,
        heal = Heal,
        Summon,
        summon = Summon,
        SummonTrap,
        SummonHoming,
    }

    public enum ActivationAttribute : byte
    {
        Passive = 0,
        Active,
        Charge,
        Toggle,
        Maintain,
        [XmlEnum("maintain")]
        __maintain = Maintain,
        Provoked,
    }

    public enum SkillTargetSlot : byte
    {
        [XmlEnum("noshow")]
        NoShow = 0,
        [XmlEnum("boost")]
        Boost,
        [XmlEnum("buff")]
        Buff,
        [XmlEnum("chant")]
        Chant,
        [XmlEnum("debuff")]
        Debuff,
        [XmlEnum("none")]
        None,
        [XmlEnum("special")]
        Special,
        [XmlEnum("special2")]
        Special2,
    }

    public enum FirstTarget : byte
    {
        Me = 0,
        [XmlEnum("ME")]
        __ME = Me,
        [XmlEnum("me")]
        __me = Me,
        Target,
        [XmlEnum("target")]
        __target = Target,
        TargetOrMe,
        [XmlEnum("TargetorMe")]
        __TargetorMe = TargetOrMe,
        Point,
        MyPet,
        Target_MyParty_NonVisible,
    }

    public enum SkillEffectTargetType : byte
    {
        Target_Only,
    }

    public enum SkillEffectType : byte
    {
        AbsoluteSnare,
        AbsoluteSlow,
        Activate_Enslave,
        AlwaysBlock,
        AlwaysDodge,
        AlwaysParry,
        AlwaysResist,
        Amr_Mastery,
        Aura,
        BackDashATK,
        Bind,
        Bleed,
        Blind,
        BoostDropRate,
        BoostHate,
        BoostHealEffect,
        BoostSkillCastingTime,
        BoostSkillCost,
        BoostSpellAttackEffect,
        BuffBind,
        BuffSilence,
        BuffSleep,
        BuffStun,
        Cannon,
        CarveSignet,
        ChangeHateOnAttacked,
        ConvertHeal,
        CloseAerial,
        CondSkillLauncher,
        Confuse,
        Curse,
        DashATK,
        DeathBlow,
        DeBoostHealAmount,
        Deform,
        DelayedFPATK_Instant,
        DelayedSkill,
        DelayedSpellATK_Instant,
        Disease,
        Dispel,
        DispelBuff,
        DispelBuffCounterATK,
        DispelDeBuff,
        DispelDebuffPhysical,
        DispelDebuffMental,
        DispelNpcBuff,
        DispelNPCDebuff,
        DPHeal_Instant,
        DPHeal,
        DPTransfer,
        DRBoost,
        Dummy,
        Evade,
        ExtendAuraRange,
        Fall,
        Fear,
        Flyoff,
        FPATK,
        FPATK_Instant,
        FPHeal,
        FPHeal_Instant,
        Heal,
        HealCastorOnAttacked,
        HealCastorOnTargetDead,
        Heal_Instant,
        Hide,
        HiPass,
        HostileUp,
        IntervalSkill,
        InvulnerableWing,
        MagicCounterATK,
        MoveBehindATK,
        MPAttack,
        MPAttack_Instant,
        MPHeal,
        MPHeal_Instant,
        NoFly,
        NoReduceSpellATK_Instant,
        NoDeathPenalty,
        NoResurrectPenalty,
        OneTimeBoostHealEffect,
        OneTimeBoostSkillAttack,
        OneTimeBoostSkillCritical,
        OpenAerial,
        Paralyze,
        PetOrderUseUltraSkill,
        Petrification,
        Poison,
        Polymorph,
        Protect,
        ProcATK_Instant,
        ProcDPHeal_Instant,
        ProcHeal_Instant,
        ProcFpHeal_Instant,
        ProcMPHeal_Instant,
        Provoker,
        Pulled,
        RandomMoveLoc,
        Rebirth,
        Recall_Instant,
        Reflector,
        Resurrect,
        ResurrectBase,
        ResurrectPositional,
        ReturnHome,
        ReturnPoint,
        Root,
        Sanctuary,
        Search,
        Signet,
        Sleep,
        ShieldMastery,
        SkillATKDrain_Instant,
        SkillATK_Instant,
        SkillLauncher,
        SpellATK,
        SpellATKDrain,
        SpellATKDrain_Instant,
        SpellATK_Instant,
        ShapeChange,
        Shield,
        SignetBurst,
        Silence,
        Simple_Root,
        Slow,
        Snare,
        Spin,
        Stagger,
        StatBoost,
        StatDown,
        StatUp,
        Stumble,
        Stun,
        SubTypeBoostResist,
        SubTypeExtendDuration,
        Summon,
        SummonBindingGroupGate,
        SummonGroupGate,
        SummonHoming,
        SummonServant,
        SummonSkillArea,
        SummonTotem,
        SummonTrap,
        SwitchHostile,
        SwitchHPMP_Instant,
        TargetTeleport,
        WeaponStatBoost,
        WeaponStatUp,
        Wpn_Dual,
        Wpn_Mastery,
        XPBoost,
    }

    [Flags]
    public enum AlteredState
    {
        Buff = 0,
        Poison = 1,
        Bleed = 1 << 1,
        Paralyze = 1 << 2,
        Sleep = 1 << 3,
        Root = 1 << 4,
        Blind = 1 << 5,
        Unk = 1 << 6,
        Disease = 1 << 7,
        Silence = 1 << 8,
        Fear = 1 << 9,
        Curse = 1 << 10,
        Chaos = 1 << 11,
        Stun = 1 << 12,
        Petrification = 1 << 13,
        Stumble = 1 << 14,
        Stagger = 1 << 15,
        OpenAerial = 1 << 16,
        Snare = 1 << 17,
        Slow = 1 << 18,
        Spin = 1 << 19,
        Bind = 1 << 20,
        Deform = 1 << 21,
        CannotMove = 1 << 22,
        CannotFly = 1 << 23,
        Knockback = 1 << 24,
        Invisible = 1 << 25,
        StunLike = 1 << 26,//TODO
        _flying,
        _Nflying,
    }

    public enum SkillEffectHopType : byte
    {
        Damage,
        SkillLv,
    }
    public enum TribeRelationBases
    {
        PC,
        PC_Dark,
        PC_Dragon,
        General,
        General_Dark,
        General_Dragon,
        Guard,
        Guard_Dark,
        Guard_Dragon,
        Field_Object_Light,//TODO
        Field_Object_Dark,//TODO
        Field_Object_Dragon,//TODO
        UseAll,//TODO
        Monster,
        Npc,
        None
    }
    public enum ChatType : byte
    {
        Normal = 0,
        Shout = 3,
        Whisper = 4,
        Group = 5,
        Alliance = 6,
        GroupLeader = 7,
        League = 8,
        LeagueLeader = 9,
        Legion = 10,
        Command = 24,

        Yellow = 0x24
    }
}
