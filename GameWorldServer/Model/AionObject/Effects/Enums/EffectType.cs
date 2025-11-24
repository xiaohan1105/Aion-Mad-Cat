using GameWorldServer.Model.AionObject.Effects.Templates;
using GameWorldServer.Model.AionObject.Effects.Templates.Types;
using GameWorldServer.Model.Skills.Templates;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace GameWorldServer.Model.AionObject.Effects.Enums
{
    public enum EffectType : short
    {
        SkillATKInstant,
        SpellATK,
        SpellATKInstant,
        Heal,
        MpHeal,
        HealInstant,
        MpHealInstant,
        StatBoost,
        StatUp,
        StatDown,
        WpnMastery,
        AmrMastery,
        Protect,
        AlwaysHit,
        SpellAbsorb,
        SpellBurst,
        AlwaysDodge,
        AlwaysParry,
        AlwaysBlock,
        ConvertHeal,
        Reflector,
        CaseHeal,
        Stun,
        SkillATKDrainInstant,
        SpellATKDrainInstant,
        Poison,
        Bleed,
        Paralyze,
        Sleep,
        Root,
        Hide,
        Search,
        Petrification,
        Blind,
        Shield,
        Charm,
        Disease,
        Silence,
        Fear,
        Curse,
        Confuse,
        Summon,
        WpnDual,
        Enslave,
        ActivateEnslave,
        ReturnHome,
        SummonHoming,
        Polymorph,
        ShapeChange,
        RideRobot,
        Dispel,
        Provoker,
        WeaponStatBoost,
        Stumble,
        Stagger,
        OpenAerial,
        CloseAerial,
        FlyOff,
        SkillLauncher,
        DPTransfer,
        DeathBlow,
        Fall,
        CurFlyTime,
        CurFlyCoolTime,
        Resurrect,
        Rebirth,
        Snare,
        Slow,
        Spin,
        Aura,
        SummonTrap,
        SummonSkillArea,
        SummonTotem,
        SummonShadow,
        ExtendAuraRange,
        SubTypeExtendDuration,
        SubTypeBoostResist,
        OneTimeTypeBoostSkillLevel,
        BoostSkillCost,
        CondSkillLauncher,
        BoostHealEffect,
        OneTimeBoostHealEffect,
        ShieldMastery,
        RandomMoveLoc,
        BoostHate,
        ChangeHateOnAttacked,
        ShieldMasteryBoost,
        DispelBuff,
        DispelDebuff,
        DispelDebuffPhysical,
        DispelDebuffMental,
        ProcHealInstant,
        ProcMpHealInstant,
        ProcATKInstant,
        HostileUp,
        Dummy,
        Bind,
        DelayedSpellATKInstant,
        DashATK,
        BackDashATK,
        MoveBehindATK,
        OutOfSight,
        SummonGroupGate,
        PetOrderUseUltraSkill,
        BoostDropRate,
        ProcATKInstantRatio,
        WeaponStatUp,
        BoostSkillToggleCost,
        BoostSkillCastingTime,
        AlwaysResist,
        AlwaysNoResist,
        Sprint,
        MagicCounterATK,
        DispelBuffCounterATK,
        CarveSignet,
        SignetBurst,
        Signet,
        MpAttackInstant,
        SwitchHpMpInstant,
        HealCastorOnAttacked,
        OneTimeBoostSkillAttack,
        DeBoostHealAmount,
        NoFly,
        Deform,
        ResurrectPositional,
        Pulled,
        SwitchHostile,
        SummonServant,
        OneTimeBoostSkillCritical,
        BoostSpellAttackEffect,
        SummonBindingGroupGate,
        HealCastorOnTargetDead,
        SpellATKDrain,
        FpHealInstant,
        FpHeal,
        ProcFpHealInstant,
        FpATKInstant,
        FpATK,
        DelayedFPATKInstant,
        ReturnPoint,
        PetOrderUnSummon,
        MpAttack,
        DPHealInstant,
        DPHeal,
        ProcDPHealInstant,
        XPBoost,
        DRBoost,
        Cannon,
        InvulnerableWing,
        SimpleRoot,
        InterruptInstant,
        RecallInstant,
        DispelNpcBuff,
        DispelNpcDebuff,
        DispelNpcDebuffPhysical,
        DispelNpcDebuffMental,
        Sanctuary,
        ResurrectBase,
        DelayedSkill,
        IntervalSkill,
        NoReduceSpellATKInstant,
        BuffStun,
        BuffSleep,
        BuffSilence,
        BuffBind,
        Evade,
        AbsoluteSnare,
        AbsoluteSlow,
        TargetTeleport,
        NoResurrectPenalty,
        NoDeathPenalty,
        HiPass,
        SummonHouseGate,
        ProcVPHealInstant,
        SummonFunctionalNPC,
        AbsoluteStatToPCBuff,
        AbsoluteStatToPCDebuff,
        APBoost,
        GatherPointBoost,
        ExtractGatherPointBoost,
        CombinePointBoost,
        MenuisierCombinePointBoost,
        SkillCooltimeReset,
        Escape,
        MpShield,
        OneTimeBoostMpHealEffect,
        BoostMpHealEffect,
        SupportEvent,
        AbsoluteEXPPointHealInstant,
        Utility,
        TargetChange,
        DispelAllCounterATK,
        CaseStatUp,
        StatReform,
        AbsoluteAPPointHealInstant,
        ProcStunlike,
        CaseSkill,
        CancelCasting,
        TargetChannelling,
        SummonChannellingArea,
        SkillATKDrain,
        HealAndFireOnZeroHp,
        OnetimeGetBoostedDamage,
        WorldPlayTime,
        AbsoluteFamePointHealInstant,
        FXPBoost,
        SimpleMoveBack,


        None
    }

    public static class EffectAcionFunctions
    {
        private static Dictionary<EffectType, Type> m_effetTemplates;
        public static AEffectTemplate GetEffectTemplate(this EffectType effectAction, SkillTemplate skillTemplate)
        {
            if (m_effetTemplates == null)
            {
                m_effetTemplates = new Dictionary<EffectType, Type>();
                foreach (EffectType type in Enum.GetValues(typeof(EffectType)))
                {
                    var templateType = Assembly.GetEntryAssembly().GetTypes().FirstOrDefault(t => !t.IsAbstract && t.IsClass && !t.IsGenericType && t.Name == $"{type}EffectTemplate");
                    if (templateType != null)
                    {
                        m_effetTemplates.Add(type, templateType);
                    }
                }
            }
            if (m_effetTemplates.ContainsKey(effectAction))
            {
                return (AEffectTemplate)Activator.CreateInstance(m_effetTemplates[effectAction], skillTemplate);
            }
            switch (effectAction)//Just for see how many is done
            {
                case EffectType.SkillATKInstant:
                    return new SkillATKInstantEffectTemplate(skillTemplate);
                case EffectType.SpellATK:
                    return new SpellATKEffectTemplate(skillTemplate);
                case EffectType.SpellATKInstant:
                    return new SpellATKInstantEffectTemplate(skillTemplate);
                case EffectType.Heal:
                    return new HealEffectTemplate(skillTemplate);
                case EffectType.MpHeal:
                    return new MpHealEffectTemplate(skillTemplate);
                case EffectType.HealInstant:
                    return new HealInstantEffectTemplate(skillTemplate);
                case EffectType.MpHealInstant:
                    return new MpHealInstantEffectTemplate(skillTemplate);
                case EffectType.StatBoost:
                    return new StatBoostEffectTemplate(skillTemplate);
                case EffectType.StatUp:
                    return new StatUpEffectTemplate(skillTemplate);
                case EffectType.StatDown:
                    return new StatDownEffectTemplate(skillTemplate);
                case EffectType.WpnMastery:
                    return new WpnMasteryEffectTemplate(skillTemplate);
                case EffectType.AmrMastery:
                    return new AmrMasteryEffectTemplate(skillTemplate);
                case EffectType.Protect:
                    return new ProtectEffectTemplate(skillTemplate);
                case EffectType.AlwaysHit:
                    return new AlwaysHitEffectTemplate(skillTemplate);
                case EffectType.SpellAbsorb://Not found in templates
                    break;
                case EffectType.SpellBurst://Not found in templates
                    break;
                case EffectType.AlwaysDodge:
                    return new AlwaysDodgeEffectTemplate(skillTemplate);
                case EffectType.AlwaysParry:
                    return new AlwaysParryEffectTemplate(skillTemplate);
                case EffectType.AlwaysBlock:
                    return new AlwaysBlockEffectTemplate(skillTemplate);
                case EffectType.ConvertHeal:
                    return new ConvertHealEffectTemplate(skillTemplate);
                case EffectType.Reflector:
                    return new ReflectorEffectTemplate(skillTemplate);
                case EffectType.CaseHeal:
                    return new CaseHealEffectTemplate(skillTemplate);
                case EffectType.Stun:
                    return new StunEffectTemplate(skillTemplate);
                case EffectType.SkillATKDrainInstant:
                    return new SkillATKDrainInstantEffectTemplate(skillTemplate);
                case EffectType.SpellATKDrainInstant:
                    return new SpellATKDrainInstantEffectTemplate(skillTemplate);
                case EffectType.Poison:
                    return new PoisonEffectTemplate(skillTemplate);
                case EffectType.Bleed:
                    return new BleedEffectTemplate(skillTemplate);
                case EffectType.Paralyze:
                    return new ParalyzeEffectTemplate(skillTemplate);
                case EffectType.Sleep:
                    return new SleepEffectTemplate(skillTemplate);
                case EffectType.Root:
                    return new RootEffectTemplate(skillTemplate);
                case EffectType.Hide:
                    return new HideEffectTemplate(skillTemplate);
                case EffectType.Search:
                    return new SearchEffectTemplate(skillTemplate);
                case EffectType.Petrification:
                    return new PetrificationEffectTemplate(skillTemplate);
                case EffectType.Blind:
                    return new BlindEffectTemplate(skillTemplate);
                case EffectType.Shield:
                    return new ShieldEffectTemplate(skillTemplate);
                case EffectType.Charm://Not found in templates
                    break;
                case EffectType.Disease:
                    return new DiseaseEffectTemplate(skillTemplate);
                case EffectType.Silence:
                    return new SilenceEffectTemplate(skillTemplate);
                case EffectType.Fear:
                    return new FearEffectTemplate(skillTemplate);
                case EffectType.Curse:
                    return new CurseEffectTemplate(skillTemplate);
                case EffectType.Confuse:
                    return new ConfuseEffectTemplate(skillTemplate);
                case EffectType.Summon:
                    return new SummonEffectTemplate(skillTemplate);
                case EffectType.WpnDual:
                    return new WpnDualEffectTemplate(skillTemplate);
                case EffectType.Enslave://Not found in templates
                    break;
                case EffectType.ActivateEnslave://Not found in templates
                    break;
                case EffectType.ReturnHome:
                    return new ReturnHomeEffectTemplate(skillTemplate);
                case EffectType.SummonHoming:
                    return new SummonHomingEffectTemplate(skillTemplate);
                case EffectType.Polymorph:
                    return new PolymorphEffectTemplate(skillTemplate);
                case EffectType.ShapeChange:
                    return new ShapeChangeEffectTemplate(skillTemplate);
                case EffectType.RideRobot:
                    return new RideRobotEffectTemplate(skillTemplate);
                case EffectType.Dispel:
                    return new DispelEffectTemplate(skillTemplate);
                case EffectType.Provoker:
                    return new ProvokerEffectTemplate(skillTemplate);
                case EffectType.WeaponStatBoost:
                    return new WeaponStatBoostEffectTemplate(skillTemplate);
                case EffectType.Stumble:
                    return new StumbleEffectTemplate(skillTemplate);
                case EffectType.Stagger:
                    return new StaggerEffectTemplate(skillTemplate);
                case EffectType.OpenAerial:
                    return new OpenAerialEffectTemplate(skillTemplate);
                case EffectType.CloseAerial:
                    return new CloseAerialEffectTemplate(skillTemplate);
                case EffectType.FlyOff:
                    return new FlyOffEffectTemplate(skillTemplate);
                case EffectType.SkillLauncher:
                    return new SkillLauncherEffectTemplate(skillTemplate);
                case EffectType.DPTransfer:
                    return new DPTransferEffectTemplate(skillTemplate);
                case EffectType.DeathBlow://Not found in templates
                    break;
                case EffectType.Fall:
                    return new FallEffectTemplate(skillTemplate);
                case EffectType.CurFlyTime://Not found in templates
                    break;
                case EffectType.CurFlyCoolTime://Not found in templates
                    break;
                case EffectType.Resurrect:
                    return new ResurrectEffectTemplate(skillTemplate);
                case EffectType.Rebirth:
                    return new RebirthEffectTemplate(skillTemplate);
                case EffectType.Snare:
                    return new SnareEffectTemplate(skillTemplate);
                case EffectType.Slow:
                    return new SlowEffectTemplate(skillTemplate);
                case EffectType.Spin:
                    return new SpinEffectTemplate(skillTemplate);
                case EffectType.Aura:
                    return new AuraEffectTemplate(skillTemplate);
                case EffectType.SummonTrap:
                    return new SummonTrapEffectTemplate(skillTemplate);
                case EffectType.SummonSkillArea:
                    return new SummonSkillAreaEffectTemplate(skillTemplate);
                case EffectType.SummonTotem:
                    return new SummonTotemEffectTemplate(skillTemplate);
                case EffectType.SummonShadow://Not found in templates
                    break;
                case EffectType.ExtendAuraRange:
                    return new ExtendAuraRangeEffectTemplate(skillTemplate);
                case EffectType.SubTypeExtendDuration://Not found in templates
                    break;
                case EffectType.SubTypeBoostResist:
                    return new SubTypeBoostResistEffectTemplate(skillTemplate);
                case EffectType.OneTimeTypeBoostSkillLevel://Not found in templates
                    break;
                case EffectType.BoostSkillCost:
                    return new BoostSkillCostEffectTemplate(skillTemplate);
                case EffectType.CondSkillLauncher:
                    return new CondSkillLauncherEffectTemplate(skillTemplate);
                case EffectType.BoostHealEffect:
                    return new BoostHealEffectTemplate(skillTemplate);
                case EffectType.OneTimeBoostHealEffect:
                    return new OneTimeBoostHealEffectTemplate(skillTemplate);
                case EffectType.ShieldMastery:
                    return new ShieldMasteryEffectTemplate(skillTemplate);
                case EffectType.RandomMoveLoc:
                    return new RandomMoveLocEffectTemplate(skillTemplate);
                case EffectType.BoostHate:
                    return new BoostHateEffectTemplate(skillTemplate);
                case EffectType.ChangeHateOnAttacked://Not found in templates
                    break;
                case EffectType.ShieldMasteryBoost://Not found in templates
                    break;
                case EffectType.DispelBuff:
                    return new DispelBuffEffectTemplate(skillTemplate);
                case EffectType.DispelDebuff:
                    return new DispelDebuffEffectTemplate(skillTemplate);
                case EffectType.DispelDebuffPhysical:
                    return new DispelDebuffPhysicalEffectTemplate(skillTemplate);
                case EffectType.DispelDebuffMental:
                    return new DispelDebuffMentalEffectTemplate(skillTemplate);
                case EffectType.ProcHealInstant:
                    return new ProcHealInstantEffectTemplate(skillTemplate);
                case EffectType.ProcMpHealInstant:
                    return new ProcMpHealInstantEffectTemplate(skillTemplate);
                case EffectType.ProcATKInstant:
                    return new ProcATKInstantEffectTemplate(skillTemplate);
                case EffectType.HostileUp:
                    return new HostileUpEffectTemplate(skillTemplate);
                case EffectType.Dummy:
                    return new DummyEffectTemplate(skillTemplate);
                case EffectType.Bind:
                    return new BindEffectTemplate(skillTemplate);
                case EffectType.DelayedSpellATKInstant:
                    return new DelayedSpellATKInstantEffectTemplate(skillTemplate);
                case EffectType.DashATK:
                    return new DashATKEffectTemplate(skillTemplate);
                case EffectType.BackDashATK:
                    return new BackDashATKEffectTemplate(skillTemplate);
                case EffectType.MoveBehindATK:
                    return new MoveBehindATKEffectTemplate(skillTemplate);
                case EffectType.OutOfSight:
                    break;
                case EffectType.SummonGroupGate:
                    return new SummonGroupGateEffectTemplate(skillTemplate);
                case EffectType.PetOrderUseUltraSkill:
                    break;
                case EffectType.BoostDropRate:
                    return new BoostDropRateEffectTemplate(skillTemplate);
                case EffectType.ProcATKInstantRatio://Not found in templates
                    break;
                case EffectType.WeaponStatUp:
                    return new WeaponStatUpEffectTemplate(skillTemplate);
                case EffectType.BoostSkillToggleCost://Not found in templates
                    break;
                case EffectType.BoostSkillCastingTime:
                    return new BoostSkillCastingTimeEffectTemplate(skillTemplate);
                case EffectType.AlwaysResist:
                    return new AlwaysResistEffectTemplate(skillTemplate);
                case EffectType.AlwaysNoResist:
                    return new AlwaysNoResistEffectTemplate(skillTemplate);
                case EffectType.Sprint://Not found in templates
                    break;
                case EffectType.MagicCounterATK:
                    return new MagicCounterATKEffectTemplate(skillTemplate);
                case EffectType.DispelBuffCounterATK:
                    break;
                case EffectType.CarveSignet:
                    return new CarveSignetEffectTemplate(skillTemplate);
                case EffectType.SignetBurst:
                    return new SignetBurstEffectTemplate(skillTemplate);
                case EffectType.Signet:
                    return new SignetEffectTemplate(skillTemplate);
                case EffectType.MpAttackInstant:
                    return new MpAttackInstantEffectTemplate(skillTemplate);
                case EffectType.SwitchHpMpInstant:
                    return new SwitchHpMpInstantEffectTemplate(skillTemplate);
                case EffectType.HealCastorOnAttacked:
                    break;
                case EffectType.OneTimeBoostSkillAttack:
                    return new OneTimeBoostSkillAttackEffectTemplate(skillTemplate);
                case EffectType.DeBoostHealAmount:
                    break;
                case EffectType.NoFly:
                    return new NoFlyEffectTemplate(skillTemplate);
                case EffectType.Deform:
                    return new DeformEffectTemplate(skillTemplate);
                case EffectType.ResurrectPositional:
                    break;
                case EffectType.Pulled:
                    return new PulledEffectTemplate(skillTemplate);
                case EffectType.SwitchHostile:
                    break;
                case EffectType.SummonServant:
                    return new SummonServantEffectTemplate(skillTemplate);
                case EffectType.OneTimeBoostSkillCritical:
                    break;
                case EffectType.BoostSpellAttackEffect:
                    break;
                case EffectType.SummonBindingGroupGate:
                    break;
                case EffectType.HealCastorOnTargetDead:
                    break;
                case EffectType.SpellATKDrain:
                    break;
                case EffectType.FpHealInstant:
                    break;
                case EffectType.FpHeal:
                    break;
                case EffectType.ProcFpHealInstant:
                    break;
                case EffectType.FpATKInstant:
                    break;
                case EffectType.FpATK:
                    break;
                case EffectType.DelayedFPATKInstant:
                    break;
                case EffectType.ReturnPoint:
                    return new ReturnPointEffectTemplate(skillTemplate);
                case EffectType.PetOrderUnSummon:
                    break;
                case EffectType.MpAttack:
                    return new MpAttackEffectTemplate(skillTemplate);
                case EffectType.DPHealInstant:
                    break;
                case EffectType.DPHeal:
                    break;
                case EffectType.ProcDPHealInstant:
                    break;
                case EffectType.XPBoost:
                    break;
                case EffectType.DRBoost:
                    break;
                case EffectType.Cannon:
                    break;
                case EffectType.InvulnerableWing:
                    break;
                case EffectType.SimpleRoot:
                    break;
                case EffectType.InterruptInstant:
                    break;
                case EffectType.RecallInstant:
                    return new RecallInstantEffectTemplate(skillTemplate);
                case EffectType.DispelNpcBuff:
                    break;
                case EffectType.DispelNpcDebuff:
                    break;
                case EffectType.DispelNpcDebuffPhysical:
                    break;
                case EffectType.DispelNpcDebuffMental:
                    break;
                case EffectType.Sanctuary:
                    return new SanctuaryEffectTemplate(skillTemplate);
                case EffectType.ResurrectBase:
                    break;
                case EffectType.DelayedSkill:
                    return new DelayedSkillEffectTemplate(skillTemplate);
                case EffectType.IntervalSkill:
                    break;
                case EffectType.NoReduceSpellATKInstant:
                    return new NoReduceSpellATKInstantEffectTemplate(skillTemplate);
                case EffectType.BuffStun:
                    break;
                case EffectType.BuffSleep:
                    break;
                case EffectType.BuffSilence:
                    break;
                case EffectType.BuffBind:
                    break;
                case EffectType.Evade:
                    break;
                case EffectType.AbsoluteSnare:
                    break;
                case EffectType.AbsoluteSlow:
                    break;
                case EffectType.TargetTeleport:
                    break;
                case EffectType.NoResurrectPenalty:
                    break;
                case EffectType.NoDeathPenalty:
                    break;
                case EffectType.HiPass:
                    break;
                case EffectType.SummonHouseGate:
                    break;
                case EffectType.ProcVPHealInstant:
                    break;
                case EffectType.SummonFunctionalNPC:
                    break;
                case EffectType.AbsoluteStatToPCBuff:
                    break;
                case EffectType.AbsoluteStatToPCDebuff:
                    break;
                case EffectType.APBoost:
                    break;
                case EffectType.GatherPointBoost:
                    break;
                case EffectType.ExtractGatherPointBoost:
                    break;
                case EffectType.CombinePointBoost:
                    break;
                case EffectType.MenuisierCombinePointBoost:
                    break;
                case EffectType.SkillCooltimeReset:
                    return new SkillCooltimeResetEffectTemplate(skillTemplate);
                case EffectType.Escape:
                    break;
                case EffectType.MpShield:
                    break;
                case EffectType.OneTimeBoostMpHealEffect:
                    break;
                case EffectType.BoostMpHealEffect:
                    break;
                case EffectType.SupportEvent:
                    break;
                case EffectType.AbsoluteEXPPointHealInstant:
                    break;
                case EffectType.Utility:
                    break;
                case EffectType.TargetChange:
                    break;
                case EffectType.DispelAllCounterATK:
                    break;
                case EffectType.CaseStatUp:
                    break;
                case EffectType.StatReform:
                    return new StatreformEffectTemplate(skillTemplate);
                case EffectType.AbsoluteAPPointHealInstant:
                    break;
                case EffectType.ProcStunlike:
                    break;
                case EffectType.CaseSkill:
                    break;
                case EffectType.CancelCasting:
                    break;
                case EffectType.TargetChannelling:
                    break;
                case EffectType.SummonChannellingArea:
                    break;
                case EffectType.SkillATKDrain:
                    break;
                case EffectType.HealAndFireOnZeroHp:
                    break;
                case EffectType.OnetimeGetBoostedDamage:
                    break;
                case EffectType.WorldPlayTime:
                    break;
                case EffectType.AbsoluteFamePointHealInstant:
                    break;
                case EffectType.FXPBoost:
                    break;
                default:
                    break;
            }
            return null;
        }
        public static bool IsStatModifier(this EffectType effectAction)
        {
            switch (effectAction)
            {
                case EffectType.StatBoost:
                case EffectType.StatUp:
                case EffectType.StatDown:
                case EffectType.BoostSkillCastingTime:
                    return true;
                default:
                    return false;
            }
        }
        public static bool IsHeal(this EffectType effectAction)
        {
            switch (effectAction)
            {
                case EffectType.Heal:
                case EffectType.HealInstant:
                case EffectType.HealCastorOnAttacked:
                case EffectType.HealCastorOnTargetDead:
                    return true;
                default:
                    return false;
            }
        }
        public static int GetDefaultSkill(this EffectType effectAction)
        {
            switch (effectAction)
            {
                case EffectType.Stagger:
                    return 8217;
                case EffectType.Stumble:
                    return 8218;
                case EffectType.SimpleMoveBack:
                    return 8219;
                case EffectType.Spin:
                    return 8223;
                case EffectType.FlyOff:
                    return 8696;
                default:
                    return 0;
            }
        }
    }
}
