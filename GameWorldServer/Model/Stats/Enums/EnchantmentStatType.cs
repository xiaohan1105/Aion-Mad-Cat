namespace GameWorldServer.Model.Stats.Enums
{
    public enum EnchantmentStatType
    {
        DamagePhysical = 1,
        DamageMagical = 2,
        CriticalPhysical = 3,
        CriticalMagical = 4,
        HitAccuracy = 5,
        Parry = 6,
        MagicalSkillBoost = 7,
        MagicalHitAccuracy = 8,
        AttackDelay = 9,
        PhysicalDefend = 10,
        MagicalDefend = 11,
        MagicalResist = 12,
        MaxHp = 13,
        PhysicalCriticalReduceRate = 14,
        MagicalSkillBoostResist = 15,
        Block = 16,
        PhysicalCriticalDamageReduce = 17,
        Dodge = 18,
        DamageReduce = 19,
        PvpdefendratioPhysical = 20,
        PvpdefendratioMagical = 21,


        Pvpdodge = 24,
        Pvpblock = 25,
        Pvpparry = 26,
        Pvphitaccuracy = 27,
        PvPMagicalresist = 28,
        PvPMagicalHitaccuracy = 29,
        DamagePhysicalO = 30,
        DamageMagicalO = 31,
        HitAccuracyO = 32,
        CriticalPhysicalO = 33,
        CriticalMagicalO = 34,
        MagicalSkillBoostO = 35,
        MagicalHitAccuracyO = 36,
        HealSkillBoostO = 37,
        BoostCastingTimeO = 38,
        AttackDelayO = 39,
        SpeedO = 40,
        FlySpeedO = 41,
        MaxHpO = 42,
        MaxMpO = 43,
        MaxFpO = 44,
        PhysicalDefendO = 45,
        ParryO = 46,
        BlockO = 47,
        DodgeO = 48,
        PhysicalCriticalReduceRateO = 49,
        PhysicalCriticalDamageReduceO = 50,
        MagicalResistO = 51,
        MagicalSkillBoostResistO = 52,
        MagicalCriticalDamageReduceO = 53,
        MagicalCriticalReduceRateO = 54,
        ProcreducerateO = 55,
        BoosthateO = 56,
        PvpattackratioPhysicalO = 57,
        PvpattackratioMagicalO = 58,
        PvpdefendratioPhysicalO = 59,
        PvpdefendratioMagicalO = 60,
        PvpdodgeO = 61,
        PvpblockO = 62,
        PvpparryO = 63,
        PvphitaccuracyO = 64,
        PvpmagicalresistO = 65,
        PvpmagicalhitaccuracyO = 66,
        ArparalyzeO = 67,
        ArsilenceO = 68,
        ArstunO = 69,
        ArstumbleO = 70,
        ArstaggerO = 71,
        ArspinO = 72,
        AropenareialO = 73,
        ArpoisonO = 74,
        ArbleedO = 75,
        ArsleepO = 76,
        ArrootO = 77,
        ArblindO = 78,
        ArbindO = 78,
        ArcharmO = 79,
        ArdiseaseO = 80,
        ArfearO = 81,
        ArcurseO = 82,
        ArconfuseO = 83,
        ArperificationO = 84,
        ArsnareO = 85,
        ArslowO = 86,
        ParalyzeArpO = 87,
        SilenceArpO = 88,
        StunArpO = 89,
        StumbleArpO = 90,
        StaggerArpO = 91,
        SpinArpO = 92,
        OpenAreialArpO = 93,
        PoisonArpO = 94,
        BleedArpO = 95,
        SleepArpO = 96,
        RootArpO = 97,
        BlindArpO = 98,
        CharmArpO = 99,
        DiseaseArpO = 100,
        FearArpO = 101,
        CurseArpO = 102,
        ConfuseArpO = 103,
        PerificationArpO = 104,
        SnareArpO = 105,
        SlowArpO = 106,
        FlyboostSpeedO = 107,
        HstrO = 108,
        HvitO = 109,
        HdexO = 110,
        HagiO = 111,
        HknoO = 112,
        HwilO = 113,
        PveattackratioPhysicalO = 114,
        PveattackratioMagicalO = 115,
        PvpattackratioMagical = 23,
        PvpattackratioPhysical = 22,
        PvedefendratioPhysicalO = 116,
        PvedefendratioMagicalO = 117,






        PhysicalPowerBoostO = 126,
        PhysicalPowerBoostResistO = 127,
        MagicalPowerBoostO = 128,
        MagicalPowerBoostResistO = 129,
        PvpPowerBoostO = 130,
        PvpPowerBoostResistO = 131,
        PvePowerBoostO = 132,
        PvePowerBoostResistO = 133,

        Skilllevel = 135
    }

    public static class EnchantmentStatTypeFunctions
    {
        public static StatType GetStatType(this EnchantmentStatType enchantmentStat)
        {
            switch (enchantmentStat)
            {
                case EnchantmentStatType.DamagePhysical:
                    return StatType.DamagePhysical;
                case EnchantmentStatType.DamageMagical:
                    return StatType.DamageMagical;
                case EnchantmentStatType.CriticalPhysical:
                    return StatType.CriticalPhysical;
                case EnchantmentStatType.CriticalMagical:
                    return StatType.CriticalMagical;
                case EnchantmentStatType.HitAccuracy:
                    return StatType.HitAccuracy;
                case EnchantmentStatType.Parry:
                    return StatType.Parry;
                case EnchantmentStatType.MagicalSkillBoost:
                    return StatType.MagicalSkillBoost;
                case EnchantmentStatType.MagicalHitAccuracy:
                    return StatType.MagicalHitAccuracy;
                case EnchantmentStatType.AttackDelay:
                    return StatType.AttackDelay;
                case EnchantmentStatType.PhysicalDefend:
                    return StatType.PhysicalDefend;
                case EnchantmentStatType.MagicalDefend:
                    return StatType.MagicalDefend;
                case EnchantmentStatType.MagicalResist:
                    return StatType.MagicalResist;
                case EnchantmentStatType.MaxHp:
                    return StatType.MaxHp;
                case EnchantmentStatType.PhysicalCriticalReduceRate:
                    return StatType.PhysicalCriticalReduceRate;
                case EnchantmentStatType.MagicalSkillBoostResist:
                    return StatType.MagicalSkillBoostResist;
                case EnchantmentStatType.Block:
                    return StatType.Block;
                case EnchantmentStatType.PhysicalCriticalDamageReduce:
                    return StatType.PhysicalCriticalDamageReduce;
                case EnchantmentStatType.Dodge:
                    return StatType.Dodge;
                case EnchantmentStatType.DamageReduce:
                    return StatType.DamageReduce;
                case EnchantmentStatType.PvpdefendratioPhysical:
                    return StatType.PvPDefendRatioPhysical;
                case EnchantmentStatType.PvpdefendratioMagical:
                    return StatType.PvPDefendRatioMagical;
                case EnchantmentStatType.Pvpdodge:
                    return StatType.PvPDodge;
                case EnchantmentStatType.Pvpblock:
                    return StatType.PvPBlock;
                case EnchantmentStatType.Pvpparry:
                    return StatType.PvPParry;
                case EnchantmentStatType.Pvphitaccuracy:
                    return StatType.PvPHitAccuracy;
                case EnchantmentStatType.PvPMagicalresist:
                    return StatType.PvPMagicalResist;
                case EnchantmentStatType.PvPMagicalHitaccuracy:
                    return StatType.PvPMagicalHitAccuracy;
                case EnchantmentStatType.DamagePhysicalO:
                    return StatType.DamagePhysical;
                case EnchantmentStatType.DamageMagicalO:
                    return StatType.DamageMagical;
                case EnchantmentStatType.HitAccuracyO:
                    return StatType.HitAccuracy;
                case EnchantmentStatType.CriticalPhysicalO:
                    return StatType.CriticalPhysical;
                case EnchantmentStatType.CriticalMagicalO:
                    return StatType.CriticalMagical;
                case EnchantmentStatType.MagicalSkillBoostO:
                    return StatType.MagicalSkillBoost;
                case EnchantmentStatType.MagicalHitAccuracyO:
                    return StatType.MagicalHitAccuracy;
                case EnchantmentStatType.HealSkillBoostO:
                    return StatType.HealSkillBoost;
                case EnchantmentStatType.BoostCastingTimeO:
                    return StatType.BoostCastingTime;
                case EnchantmentStatType.AttackDelayO:
                    return StatType.AttackDelay;
                case EnchantmentStatType.SpeedO:
                    return StatType.Speed;
                case EnchantmentStatType.FlySpeedO:
                    return StatType.FlySpeed;
                case EnchantmentStatType.MaxHpO:
                    return StatType.MaxHp;
                case EnchantmentStatType.MaxMpO:
                    return StatType.MaxMp;
                case EnchantmentStatType.MaxFpO:
                    return StatType.MaxFp;
                case EnchantmentStatType.PhysicalDefendO:
                    return StatType.PhysicalDefend;
                case EnchantmentStatType.ParryO:
                    return StatType.Parry;
                case EnchantmentStatType.BlockO:
                    return StatType.Block;
                case EnchantmentStatType.DodgeO:
                    return StatType.Dodge;
                case EnchantmentStatType.PhysicalCriticalReduceRateO:
                    return StatType.PhysicalCriticalReduceRate;
                case EnchantmentStatType.PhysicalCriticalDamageReduceO:
                    return StatType.PhysicalCriticalDamageReduce;
                case EnchantmentStatType.MagicalResistO:
                    return StatType.MagicalResist;
                case EnchantmentStatType.MagicalSkillBoostResistO:
                    return StatType.MagicalSkillBoostResist;
                case EnchantmentStatType.MagicalCriticalDamageReduceO:
                    return StatType.MagicalCriticalDamageReduce;
                case EnchantmentStatType.MagicalCriticalReduceRateO:
                    return StatType.MagicalCriticalReduceRate;
                case EnchantmentStatType.ProcreducerateO:
                    return StatType.ProcReduceRate;
                case EnchantmentStatType.BoosthateO:
                    return StatType.BoostHate;
                case EnchantmentStatType.PvpattackratioPhysicalO:
                    return StatType.PvPAttackRatioPhysical;
                case EnchantmentStatType.PvpattackratioMagicalO:
                    return StatType.PvPAttackRatioMagical;
                case EnchantmentStatType.PvpdefendratioPhysicalO:
                    return StatType.PvPDefendRatioPhysical;
                case EnchantmentStatType.PvpdefendratioMagicalO:
                    return StatType.PvPDefendRatioMagical;
                case EnchantmentStatType.PvpdodgeO:
                    return StatType.PvPDodge;
                case EnchantmentStatType.PvpblockO:
                    return StatType.PvPBlock;
                case EnchantmentStatType.PvpparryO:
                    return StatType.PvPParry;
                case EnchantmentStatType.PvphitaccuracyO:
                    return StatType.PvPHitAccuracy;
                case EnchantmentStatType.PvpmagicalresistO:
                    return StatType.PvPMagicalResist;
                case EnchantmentStatType.PvpmagicalhitaccuracyO:
                    return StatType.PvPMagicalHitAccuracy;
                case EnchantmentStatType.ArparalyzeO:
                    return StatType.ArParalyze;
                case EnchantmentStatType.ArsilenceO:
                    return StatType.ArSilence;
                case EnchantmentStatType.ArstunO:
                    return StatType.ArStun;
                case EnchantmentStatType.ArstumbleO:
                    return StatType.ArStumble;
                case EnchantmentStatType.ArstaggerO:
                    return StatType.ArStagger;
                case EnchantmentStatType.ArspinO:
                    return StatType.ArSpin;
                case EnchantmentStatType.AropenareialO:
                    return StatType.ArOpenAreial;
                case EnchantmentStatType.ArpoisonO:
                    return StatType.ArPoison;
                case EnchantmentStatType.ArbleedO:
                    return StatType.ArBleed;
                case EnchantmentStatType.ArsleepO:
                    return StatType.ArSleep;
                case EnchantmentStatType.ArrootO:
                    return StatType.ArRoot;
                case EnchantmentStatType.ArblindO:
                    return StatType.ArBlind;
                case EnchantmentStatType.ArcharmO:
                    return StatType.ArCharm;
                case EnchantmentStatType.ArdiseaseO:
                    return StatType.ArDisease;
                case EnchantmentStatType.ArfearO:
                    return StatType.ArFear;
                case EnchantmentStatType.ArcurseO:
                    return StatType.ArCurse;
                case EnchantmentStatType.ArconfuseO:
                    return StatType.ArConfuse;
                case EnchantmentStatType.ArperificationO:
                    return StatType.ArPerification;
                case EnchantmentStatType.ArsnareO:
                    return StatType.ArSnare;
                case EnchantmentStatType.ArslowO:
                    return StatType.ArSlow;
                case EnchantmentStatType.ParalyzeArpO:
                    return StatType.ParalyzeArp;
                case EnchantmentStatType.SilenceArpO:
                    return StatType.SilenceArp;
                case EnchantmentStatType.StunArpO:
                    return StatType.StunArp;
                case EnchantmentStatType.StumbleArpO:
                    return StatType.StumbleArp;
                case EnchantmentStatType.StaggerArpO:
                    return StatType.StaggerArp;
                case EnchantmentStatType.SpinArpO:
                    return StatType.SpinArp;
                case EnchantmentStatType.OpenAreialArpO:
                    return StatType.OpenAreialArp;
                case EnchantmentStatType.PoisonArpO:
                    return StatType.PoisonArp;
                case EnchantmentStatType.BleedArpO:
                    return StatType.BleedArp;
                case EnchantmentStatType.SleepArpO:
                    return StatType.SleepArp;
                case EnchantmentStatType.RootArpO:
                    return StatType.RootArp;
                case EnchantmentStatType.BlindArpO:
                    return StatType.BlindArp;
                case EnchantmentStatType.CharmArpO:
                    return StatType.CharmArp;
                case EnchantmentStatType.DiseaseArpO:
                    return StatType.DiseaseArp;
                case EnchantmentStatType.FearArpO:
                    return StatType.FearArp;
                case EnchantmentStatType.CurseArpO:
                    return StatType.CurseArp;
                case EnchantmentStatType.ConfuseArpO:
                    return StatType.ConfuseArp;
                case EnchantmentStatType.PerificationArpO:
                    return StatType.PerificationArp;
                case EnchantmentStatType.SnareArpO:
                    return StatType.SnareArp;
                case EnchantmentStatType.SlowArpO:
                    return StatType.SlowArp;
                case EnchantmentStatType.FlyboostSpeedO:
                    return StatType.FlyBoostSpeed;
                case EnchantmentStatType.HstrO:
                    return StatType.HStr;
                case EnchantmentStatType.HvitO:
                    return StatType.HVit;
                case EnchantmentStatType.HdexO:
                    return StatType.HDex;
                case EnchantmentStatType.HagiO:
                    return StatType.HAgi;
                case EnchantmentStatType.HknoO:
                    return StatType.HKno;
                case EnchantmentStatType.HwilO:
                    return StatType.HWil;
                case EnchantmentStatType.PveattackratioPhysicalO:
                    return StatType.PvEAttackRatioPhysical;
                case EnchantmentStatType.PveattackratioMagicalO:
                    return StatType.PvEAttackRatioMagical;
                case EnchantmentStatType.PvpattackratioMagical:
                    return StatType.PvPAttackRatioMagical;
                case EnchantmentStatType.PvpattackratioPhysical:
                    return StatType.PvPAttackRatioPhysical;
                case EnchantmentStatType.PvedefendratioPhysicalO:
                    return StatType.PvEDefendRatioPhysical;
                case EnchantmentStatType.PvedefendratioMagicalO:
                    return StatType.PvEDefendRatioMagical;
                case EnchantmentStatType.PhysicalPowerBoostO:
                    return StatType.PhysicalPowerBoost;
                case EnchantmentStatType.PhysicalPowerBoostResistO:
                    return StatType.PhysicalPowerBoostResist;
                case EnchantmentStatType.MagicalPowerBoostO:
                    return StatType.MagicalPowerBoost;
                case EnchantmentStatType.MagicalPowerBoostResistO:
                    return StatType.MagicalPowerBoostResist;
                case EnchantmentStatType.PvpPowerBoostO:
                    return StatType.PvPPowerBoost;
                case EnchantmentStatType.PvpPowerBoostResistO:
                    return StatType.PvPPowerBoostResist;
                case EnchantmentStatType.PvePowerBoostO:
                    return StatType.PvEPowerBoost;
                case EnchantmentStatType.PvePowerBoostResistO:
                    return StatType.PvEPowerBoostResist;
                case EnchantmentStatType.Skilllevel:
                    return StatType.SkillLevel;
                default:
                    return StatType.None;
            }
        }
    }
}
