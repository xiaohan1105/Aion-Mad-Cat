namespace GameWorldServer.Model.Stats.Enums
{
    public enum StatType : short
    {
        None = 0,
        AllResist,
        ElementalDefendAll = AllResist,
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
        ElementalDefendWater = EdWater,
        EdAir,
        ElementalDefendAir = EdAir,
        EdEarth,
        ElementalDefendEarth = EdEarth,
        EdFire,
        ElementalDefendFire = EdFire,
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
        CancelLevel,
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
        ArOpenAerial = ArOpenAreial,
        ArSnare,
        ArSlow,
        ArSpin,
        ArBind,
        ArDeform,
        ArPulled,
        ArNoFly,
        ArSimpleRoot,
        ArAll,
        PoisonArp,
        BleedArp,
        ParalyzeArp,
        SleepArp,
        RootArp,
        BlindArp,
        CharmArp,
        DiseaseArp,
        SilenceArp,
        FearArp,
        CurseArp,
        ConfuseArp,
        StunArp,
        PerificationArp,
        StumbleArp,
        StaggerArp,
        OpenAreialArp,
        OpenAerialArp = OpenAreialArp,
        SnareArp,
        SlowArp,
        SpinArp,
        BindArp,
        DeformArp,
        PulledArp,
        SimpleRootArp,
        NoFlyArp,
        AllArp,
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
        PvPAttackRatioPhysical,
        PvPDefendRatioPhysical,
        PvPAttackRatioMagical,
        PvPDefendRatioMagical,
        PhysicalCriticalReduceRate,
        MagicalCriticalReduceRate,
        PhysicalCriticalDamageReduce,
        MagicalCriticalDamageReduce,
        PvEAttackRatio,
        PvEDefendRatio,
        PvEAttackRatioPhysical,
        PvEDefendRatioPhysical,
        PvEAttackRatioMagical,
        PvEDefendRatioMagical,
        MagicalDefend,
        MagicalSkillBoostResist,
        PMDefendNew,
        AllDefend,
        BoostChargeTime,
        HiddenPvPAttackRatio,
        HiddenPvPDefendRatio,
        HiddenPvPAttackRatioPhysical,
        HiddenPvPDefendRatioPhysical,
        HiddenPvPAttackRatioMagical,
        HiddenPvPDefendRatioMagical,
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
        FlyBoostSpeed,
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
        HiddenPvEAttackRatioPhysical,
        HiddenPvEDefendRatioPhysical,
        HiddenPvEAttackRatioMagical,
        HiddenPvEDefendRatioMagical,

        DamageReduce,//TODO ID
        DamagePhysical,//TODO ID
        DamageMagical,//TODO ID
        CriticalPhysical,//TODO ID
        CriticalMagical,//TODO ID

        CastingSpeed = -1,

        MainHandPhysicalAttack = -2,
        MainHandPhysicalCritical = -3,
        MainHandPhysicalAccuracy = -4,

        SubHandPhysicalAttack = -5,
        SubHandPhysicalCritical = -6,
        SubHandPhysicalAccuracy = -7,

        MainHandMagicalAttack = -8,
        MainHandMagicalCritical = -9,
        MainHandMagicalAccuracy = -10,

        SubHandMagicalAttack = -11,
        SubHandMagicalCritical = -12,
        SubHandMagicalAccuracy = -13,

        BoostSkillCost = -14,

        MaxReposteEnergy = -15,

        BoostCastingTimeAttack = -16,
        BoostCastingTimeHeal = -17,
        BoostCastingTimeMpHeal = -18,
        BoostCastingTimeBuff = -19,
        BoostCastingTimeDebuff = -20,
        BoostCastingTimeSummon = -21,
        BoostCastingTimeSummonTrap = -22,
        BoostCastingTimeSummonHoming = -23,
        BoostCastingTimeChant = -24
    }
    public static class StatTypeFunctions
    {
        public static int GetSign(this StatType statType)
        {
            switch (statType)
            {
                case StatType.AttackDelay:
                case StatType.BoostSkillCost:
                    return -1;
                default:
                    return 1;
            }
        }
        public static bool IsSpeed(this StatType statType)
        {
            switch (statType)
            {
                case StatType.AttackDelay:
                case StatType.Speed:
                case StatType.FlySpeed:
                case StatType.BoostCastingTime:
                case StatType.BoostChargeTime:
                case StatType.FlyBoostSpeed:
                    return true;
                default:
                    return false;
            }
        }
        public static bool IsPercent(this StatType statType)
        {
            switch (statType)
            {
                case StatType.AttackDelay:
                case StatType.Speed:
                case StatType.FlySpeed:
                case StatType.AllSpeed:
                case StatType.PvPAttackRatio:
                case StatType.PvPDefendRatio:
                case StatType.BoostCastingTime:
                case StatType.PvPAttackRatioPhysical:
                case StatType.PvPDefendRatioPhysical:
                case StatType.PvPAttackRatioMagical:
                case StatType.PvPDefendRatioMagical:
                case StatType.PvEAttackRatio:
                case StatType.PvEDefendRatio:
                case StatType.PvEAttackRatioPhysical:
                case StatType.PvEDefendRatioPhysical:
                case StatType.PvEAttackRatioMagical:
                case StatType.PvEDefendRatioMagical:
                case StatType.BoostChargeTime:
                case StatType.HiddenPvPAttackRatio:
                case StatType.HiddenPvPDefendRatio:
                case StatType.HiddenPvPAttackRatioPhysical:
                case StatType.HiddenPvPDefendRatioPhysical:
                case StatType.HiddenPvPAttackRatioMagical:
                case StatType.HiddenPvPDefendRatioMagical:
                case StatType.ProcReduceRate:
                case StatType.HiddenProcReduceRate:
                case StatType.StatRatio:
                case StatType.FlyBoostSpeed:
                case StatType.HiddenPvEAttackRatio:
                case StatType.HiddenPvEDefendRatio:
                case StatType.HiddenPvEAttackRatioPhysical:
                case StatType.HiddenPvEDefendRatioPhysical:
                case StatType.HiddenPvEAttackRatioMagical:
                case StatType.HiddenPvEDefendRatioMagical:
                case StatType.DamageReduce:
                    return true;
                default:
                    return false;
            }
        }
        public static bool IsAlteredState(this StatType statType)
        {
            switch (statType)
            {
                case StatType.ArBind:
                case StatType.ArBlind:
                case StatType.ArCharm:
                case StatType.ArConfuse:
                case StatType.ArCurse:
                case StatType.ArDeform:
                case StatType.ArFear:
                case StatType.ArOpenAreial:
                case StatType.ArParalyze:
                case StatType.ArPulled:
                case StatType.ArRoot:
                case StatType.ArSilence:
                case StatType.ArSleep:
                case StatType.ArSlow:
                case StatType.ArSnare:
                case StatType.ArSpin:
                case StatType.ArStagger:
                case StatType.ArStumble:
                case StatType.ArStun:
                    return true;
                default:
                    return false;
            }
        }
        public static bool IsArStat(this StatType statType)
        {
            switch (statType)
            {
                case StatType.ArAll:
                case StatType.ArBind:
                case StatType.ArBlind:
                case StatType.ArBleed:
                case StatType.ArCharm:
                case StatType.ArConfuse:
                case StatType.ArCurse:
                case StatType.ArDeform:
                case StatType.ArDisease:
                case StatType.ArFear:
                case StatType.ArOpenAreial:
                case StatType.ArParalyze:
                case StatType.ArPerification:
                case StatType.ArPulled:
                case StatType.ArPoison:
                case StatType.ArRoot:
                case StatType.ArSilence:
                case StatType.ArSleep:
                case StatType.ArSlow:
                case StatType.ArSnare:
                case StatType.ArSpin:
                case StatType.ArStagger:
                case StatType.ArStumble:
                case StatType.ArStun:
                case StatType.ArNoFly:
                case StatType.ArSimpleRoot:
                    return true;
                default:
                    return false;
            }
        }
        public static StatType GetAprStat(this StatType statType)
        {
            switch (statType)
            {
                case StatType.ArAll:
                    return StatType.AllArp;
                case StatType.ArBind:
                    return StatType.BindArp;
                case StatType.ArBlind:
                    return StatType.BlindArp;
                case StatType.ArBleed:
                    return StatType.BleedArp;
                case StatType.ArCharm:
                    return StatType.CharmArp;
                case StatType.ArConfuse:
                    return StatType.ConfuseArp;
                case StatType.ArCurse:
                    return StatType.CurseArp;
                case StatType.ArDeform:
                    return StatType.DeformArp;
                case StatType.ArDisease:
                    return StatType.DiseaseArp;
                case StatType.ArFear:
                    return StatType.FearArp;
                case StatType.ArOpenAreial:
                    return StatType.OpenAreialArp;
                case StatType.ArParalyze:
                    return StatType.ParalyzeArp;
                case StatType.ArPerification:
                    return StatType.PerificationArp;
                case StatType.ArPulled:
                    return StatType.PulledArp;
                case StatType.ArPoison:
                    return StatType.PoisonArp;
                case StatType.ArRoot:
                    return StatType.RootArp;
                case StatType.ArSilence:
                    return StatType.SilenceArp;
                case StatType.ArSleep:
                    return StatType.SleepArp;
                case StatType.ArSlow:
                    return StatType.SlowArp;
                case StatType.ArSnare:
                    return StatType.SnareArp;
                case StatType.ArSpin:
                    return StatType.SpinArp;
                case StatType.ArStagger:
                    return StatType.StaggerArp;
                case StatType.ArStumble:
                    return StatType.StumbleArp;
                case StatType.ArStun:
                    return StatType.StunArp;
                case StatType.ArNoFly:
                    return StatType.NoFlyArp;
                case StatType.ArSimpleRoot:
                    return StatType.SimpleRootArp;
                default:
                    return StatType.None;
            }
        }
        public static bool IsMultipart(this StatType statType)
        {
            switch (statType)
            {
                case StatType.AllPara:
                case StatType.AllResist:
                case StatType.AllSpeed:
                case StatType.ArAll:
                case StatType.ArStunLike:
                case StatType.ArMentalAb:
                case StatType.AllArp:
                case StatType.AllDefend:
                case StatType.ActiveDefend:
                case StatType.PMDefend:
                case StatType.PMAttack:
                case StatType.StrVit:
                case StatType.KnoWil:
                case StatType.AgiDex:
                case StatType.StrAgiKno:
                case StatType.VitDexWil:
                case StatType.HStr:
                case StatType.HVit:
                case StatType.HAgi:
                case StatType.HDex:
                case StatType.HKno:
                case StatType.HWil:
                    return true;
                default:
                    return false;
            }
        }
        public static StatType[] GetPartStats(this StatType statType)
        {
            switch (statType)//Végtelen ciklusra figyelni!!! Ha van 2 ami egymásra hivatkozik vagy van egymás gyerekei
            {
                case StatType.AllPara:
                    return new StatType[] { StatType.Str, StatType.Vit, StatType.Wil, StatType.Agi, StatType.Dex, StatType.Kno };
                case StatType.AllResist:
                    return new StatType[] { StatType.EdAir, StatType.EdDark, StatType.EdEarth, StatType.EdFire, StatType.EdLight, StatType.EdWater };
                case StatType.AllSpeed:
                    return new StatType[] { StatType.Speed, StatType.FlySpeed, StatType.FlyBoostSpeed, StatType.CastingSpeed };
                    #region Ar
                case StatType.ArAll:
                    return new StatType[] { StatType.ArPoison, StatType.ArBleed, StatType.ArParalyze, StatType.ArParalyze, StatType.ArSleep, StatType.ArRoot, StatType.ArBlind, StatType.ArCharm, StatType.ArDisease,
                        StatType.ArSilence, StatType.ArFear, StatType.ArCurse, StatType.ArConfuse, StatType.ArStun, StatType.ArPerification, StatType.ArStumble, StatType.ArStagger, StatType.ArOpenAreial,
                        StatType.ArSnare, StatType.ArSlow, StatType.ArSpin, StatType.ArBind, StatType.ArDeform, StatType.ArPulled, StatType.ArNoFly, StatType.ArSimpleRoot};
                case StatType.ArStunLike:
                    return new StatType[] { StatType.ArStun, StatType.ArStumble, StatType.ArStagger, StatType.ArOpenAreial, StatType.ArSpin };
                case StatType.ArMentalAb:
                    return new StatType[] { StatType.ArBleed, StatType.ArRoot, StatType.ArBlind, StatType.ArDisease, StatType.ArConfuse, StatType.ArStun, StatType.ArPerification,
                        StatType.ArStumble, StatType.ArStagger, StatType.ArOpenAreial, StatType.ArSlow, StatType.ArSnare, StatType.ArSpin, StatType.ArBind, StatType.ArPulled };
                    #endregion
                    #region Arp
                case StatType.AllArp:
                    return new StatType[] { StatType.PoisonArp, StatType.BleedArp, StatType.ParalyzeArp, StatType.SleepArp, StatType.RootArp, StatType.BlindArp, StatType.CharmArp, StatType.DiseaseArp, StatType.SilenceArp,
                    StatType.FearArp, StatType.CurseArp, StatType.ConfuseArp, StatType.StunArp, StatType.PerificationArp, StatType.StumbleArp, StatType.StaggerArp, StatType.OpenAreialArp, StatType.SnareArp, StatType.SlowArp,
                    StatType.SpinArp, StatType.BindArp, StatType.DeformArp, StatType.PulledArp, StatType.SimpleRootArp, StatType.NoFlyArp };
                #endregion
                case StatType.AllDefend:
                    return new StatType[] { StatType.MagicalDefend, StatType.PhysicalDefend, StatType.PvPDefendRatio, StatType.PvEDefendRatio };
                case StatType.ActiveDefend:
                    return new StatType[] { StatType.Dodge, StatType.Parry, StatType.Block };
                case StatType.PMDefend:
                    return new StatType[] { StatType.EdAir, StatType.EdDark, StatType.EdEarth, StatType.EdFire, StatType.EdLight, StatType.EdWater, StatType.PhysicalDefend };
                case StatType.PMAttack:
                    return new StatType[] { StatType.PhyAttack, StatType.MagicalAttack };
                case StatType.StrVit:
                    return new StatType[] { StatType.Str, StatType.Vit };
                case StatType.KnoWil:
                    return new StatType[] { StatType.Kno, StatType.Wil };
                case StatType.AgiDex:
                    return new StatType[] { StatType.Agi, StatType.Dex };
                case StatType.StrAgiKno:
                    return new StatType[] { StatType.Str, StatType.Agi, StatType.Kno };
                case StatType.VitDexWil:
                    return new StatType[] { StatType.Vit, StatType.Dex, StatType.Wil };
                case StatType.HStr:
                    return new StatType[] { StatType.PhyAttack, StatType.PhysicalDefend };
                case StatType.HVit:
                    return new StatType[] { StatType.MaxHp, StatType.HpRegen, StatType.Block };
                case StatType.HAgi:
                    return new StatType[] { StatType.HitAccuracy, StatType.Critical, StatType.MagicalHitAccuracy };
                case StatType.HDex:
                    return new StatType[] { StatType.Dodge, StatType.Parry, StatType.Concentration, StatType.PhysicalCriticalDamageReduce };
                case StatType.HKno:
                    return new StatType[] { StatType.MagicalCritical, StatType.MagicalSkillBoost, StatType.MagicalSkillBoostResist };
                case StatType.HWil:
                    return new StatType[] { StatType.MaxMp, StatType.MpRegen, StatType.MagicalResist, StatType.MagicalCriticalReduceRate };
                default:
                    return new StatType[] { };
            }
        }
    }
}
