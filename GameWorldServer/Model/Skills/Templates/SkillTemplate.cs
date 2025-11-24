using Common.Models;
using Common.Utilities;
using GameWorldServer.Data;
using GameWorldServer.Data.Templates.Models;
using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.AionObject.Effects.Templates;
using GameWorldServer.Model.AionObject.Effects.Templates.Types;
using GameWorldServer.Model.AionObject.Items.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Skills.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Serialization;

namespace GameWorldServer.Model.Skills.Templates
{
    public class SkillTemplate : ITemplate
    {
        [XmlElement("id")]
        public int Id { get; set; }
        [XmlElement("name")]
        public string Name { get; set; }
        [XmlElement("desc")]
        public string Desc;
        [XmlIgnore]
        public ClientStringTemplate Description;
        [XmlElement("type")]
        public SkillType Type;
        [XmlElement("sub_type")]
        public SkillSubType SubType;
        [XmlElement("skill_category")]
        public string Category;
        [XmlElement("skill_group_name")]
        public string GroupName;
        [XmlElement("ultra_skill")]
        public byte UltraSkill;
        [XmlElement("ultra_transfer")]
        public byte UltraTransfer;
        [XmlElement("chain_category_level")]
        public byte ChainCategoryLevel;
        [XmlElement("delay_id")]
        public ushort DelayId;
        [XmlElement("activation_attribute")]
        public ActivationAttribute ActivationAttr;
        [XmlElement("self_flying_restriction")]
        public SelfFlyingRestriction SelfFlyingRestriction = SelfFlyingRestriction.All;
        #region Cost parameters
        [XmlElement("cost_parameter")]
        public SkillCostParameter CostParameter;
        [XmlElement("cost_dp")]
        public short CostDp;
        [XmlElement("cost_start")]
        public int CostStart;//TODO
        [XmlElement("cost_end_lv")]
        public short CostEndLv;
        [XmlElement("cost_end")]
        public int CostEnd;
        [XmlElement("cost_time")]
        public int CostTime;
        [XmlElement("cost_toggle")]
        public int CostToggle;
        [XmlElement("cost_charge_weapon")]
        public int ChargeCostWpn;
        [XmlElement("cost_charge_armor")]
        public int ChargeCostArmor;
        #endregion
        #region Required weapons
        [XmlElement("required_sword")]
        public bool? RequiredSword;
        [XmlElement("required_mace")]
        public bool? RequiredMace;
        [XmlElement("required_dagger")]
        public bool? RequiredDagger;
        [XmlElement("required_orb")]
        public bool? RequiredOrb;
        [XmlElement("required_book")]
        public bool? RequiredBook;
        [XmlElement("required_2hsword")]
        public bool? Required2hSword;
        [XmlElement("required_polearm")]
        public bool? RequiredPolearm;
        [XmlElement("required_staff")]
        public bool? RequiredStaff;
        [XmlElement("required_bow")]
        public bool? RequiredBow;
        [XmlElement("required_leftweapon")]
        public LeftWeaponType RequiredLeftweapon = LeftWeaponType.None;
        [XmlElement("required_gun")]
        public bool? RequiredGun;
        [XmlElement("required_cannon")]
        public bool? RequiredCannon;
        [XmlElement("required_ride_robot")]
        public bool? RequiredRideRobot;
        [XmlElement("required_keyblade")]
        public bool? RequiredKeyBlade;
        [XmlElement("required_harp")]
        public bool? RequiredHarp;
        #endregion
        [XmlElement("target_slot")]
        public SkillTargetSlot TargetSlot;
        [XmlElement("dispel_category")]
        public string m_dispelCategory;
        [XmlElement("required_dispel_level")]
        public byte RequiredDispelLevel;
        [XmlIgnore]
        public DispelCategory DispelCategory = DispelCategory.None;
        #region Target validations
        [XmlElement("first_target")]
        public FirstTarget FirstTarget;
        [XmlElement("first_target_valid_distance")]
        public short FirstTargetValidDistance = 0;
        [XmlElement("target_range")]
        public TargetRange TargetRange;
        [XmlElement("target_species_restriction")]
        public Race TargetSpeciesRestriction = Race.None;
        [XmlElement("target_relation_restriction")]
        public TargetRelationRestriction TargetRelationRestriction = TargetRelationRestriction.None;
        [XmlElement("target_range_area_type")]
        public TargetRangeAreaType TargetRangeAreaType = TargetRangeAreaType.NoRange;
        [XmlElement("target_range_opt1")]
        public short TargetRangeOpt1 = 0;
        [XmlElement("target_range_opt2")]
        public short TargetRangeOpt2 = 0;
        [XmlElement("target_range_opt3")]
        public short TargetRangeOpt3 = 0;
        [XmlElement("target_range_opt4")]
        public TargetRangeDir TargetRangeOpt4 = TargetRangeDir.Front;
        [XmlElement("target_maxcount")]
        public int TargetMaxCount = 0;
        [XmlElement("allow_use_form_category")]
        public TransformType AllowUseFormCategory = TransformType.None;
        //[XmlElement("target_valid_status1")]
        [XmlIgnore]
        public AbnormalState TargetValidstatus1 = AbnormalState.None;
        //[XmlElement("target_valid_status2")]
        [XmlIgnore]
        public AbnormalState TargetValidstatus2 = AbnormalState.None;
        //[XmlElement("target_valid_status3")]
        [XmlIgnore]
        public AbnormalState TargetValidstatus3 = AbnormalState.None;
        //[XmlElement("target_valid_status4")]
        [XmlIgnore]
        public AbnormalState TargetValidstatus4 = AbnormalState.None;
        //[XmlElement("target_valid_status5")]
        [XmlIgnore]
        public AbnormalState TargetValidstatus5 = AbnormalState.None;
        #endregion
        [XmlElement("cancel_rate")]
        public int CancelRate;
        [XmlElement("no_save_on_logout")]
        public string __no_save_on_logout;
        [XmlElement("charge_set_name")]
        public string ChargeSetName;
        public bool NoSaveOnLogout;
        [XmlElement("change_stance")]
        public ChangeStance ChangeStance = ChangeStance.None;
        [XmlElement("itemskill_type")]
        public ItemSkillType ItemSkillType = ItemSkillType.None;
        [XmlElement("instant_skill")]
        public bool InstantSkill = false;
        [XmlElement("move_casting")]
        public bool MoveCasting = false;
        [XmlElement("peace_skill")]
        public bool PeaceSkill = false;
        [XmlElement("no_jump_cancel")]
        public bool NoJumpCancel = false;
        [XmlElement("is_familiar_skill")]
        public bool IsFamiliarSkill = false;
        [XmlElement("add_wpn_range")]
        public bool AddWpnRange = false;
        [XmlElement("conflict_id")]
        public int ConflictId = 0;
        [XmlElement("delay_time")]
        public int DelayTime;
        [XmlElement("delay_time_lv")]
        public int DelayTimeLv;

        [XmlElement("casting_delay")]
        public ushort CastingDelay;

        [XmlElement("chain_time")]
        public int ChainTime;
        [XmlElement("chain_skill_prob2")]
        public byte ChainSkillProb2 = 100;
        [XmlElement("self_chain_count")]
        public byte SelfChainCount;
        [XmlElement("prechain_count")]
        public byte PrechainCount;
        [XmlElement("chain_category_name")]
        public string ChainCategoryName;
        [XmlElement("prechain_category_name")]
        public string PrechainCategoryName;

        [XmlElement("penalty_skill_succ")]
        public string PenaltySkillSucc;
        [XmlElement("penalty_skill_succ_msg")]
        public bool PenaltySkillSuccMsg = false;

        [XmlElement("component")]
        public string Component;//Item name ami kell a skill használatához

        [XmlElement("component_count")]
        public int ComponentCount;//Item mennyiség ami kell a skill használatához


        [XmlElement("max_skill_point")]
        public short MaxSkillPoint;

        [XmlElement("pvp_damage_ratio")]
        public short PvPDamageRatio;//TODO

        //TODO allow_use_form_category

        [XmlIgnore]
        public bool HaveStatModifier;
        [XmlIgnore]
        public bool IsActive => ActivationAttr == ActivationAttribute.Active;
        [XmlIgnore]
        public bool IsCharge => ActivationAttr == ActivationAttribute.Charge;
        [XmlIgnore]
        public bool IsMaintain => ActivationAttr == ActivationAttribute.Maintain;
        [XmlIgnore]
        public bool IsPassive => ActivationAttr == ActivationAttribute.Passive;
        [XmlIgnore]
        public bool IsProvoked => ActivationAttr == ActivationAttribute.Provoked;
        [XmlIgnore]
        public bool IsToggle => ActivationAttr == ActivationAttribute.Toggle;

        [XmlAnyElement]
        public List<XmlElement> OtherElements;

        [XmlIgnore]
        public List<AEffectTemplate> Effects;

        public void PostDeserialize()
        {
            Name = Utility.Normalize(Name);
            Desc = Utility.Normalize(Desc);
            GroupName = Utility.Normalize(GroupName);
            Description = DataManager.Instance.Strings[Desc];
            NoSaveOnLogout = __no_save_on_logout?.Equals("TRUE", StringComparison.OrdinalIgnoreCase) ?? false;
            __no_save_on_logout = "";

            ChainCategoryName = Utility.Normalize(ChainCategoryName);
            PrechainCategoryName = Utility.Normalize(PrechainCategoryName);

            ChargeSetName = Utility.Normalize(ChargeSetName);

            PenaltySkillSucc = Utility.Normalize(PenaltySkillSucc);

            Effects = new List<AEffectTemplate>();

            if (m_dispelCategory != null)
                DispelCategory = Enum.Parse<DispelCategory>(m_dispelCategory.Replace("_", ""), true);

            HaveStatModifier = false;
            for (byte i = 1; i <= 35; i++)
            {
                IEnumerable<XmlElement> effectElements = OtherElements.Where(elem => elem.Name.StartsWith("effect" + i + "_"));
                if (effectElements != null && effectElements.Count() > 0)
                {
                    var typeElem = effectElements.FirstOrDefault(e => e.Name == "effect" + i + "_type");
                    if (typeElem == default) continue;
                    string type = typeElem.InnerText;
                    type = type.Replace("_", "");
                    if (int.TryParse(type, out _)) continue;
                    AEffectTemplate effect = Enum.Parse<EffectType>(type, true).GetEffectTemplate(this);

                    if (effect == null) continue;
                    if (effect.EffectType.IsStatModifier()) HaveStatModifier = true;
                    effect.Order = i;
                    foreach (var element in effectElements)
                    {
                        switch (element.Name.ToLower().Substring(("effect" + i + "_").Length))
                        {
                            case "noresist":
                                effect.NoResist = element.InnerXml == "1";
                                break;
                            case "remain1":
                                effect.Remain1 = int.Parse(element.InnerXml);
                                break;
                            case "remain2":
                                effect.Remain2 = int.Parse(element.InnerXml);
                                break;
                            case "randomtime":
                                effect.RandomTime = int.Parse(element.InnerXml);
                                break;
                            case "effectid":
                                effect.EffectId = int.Parse(element.InnerXml);
                                break;
                            case "target_type":
                                effect.TargetType = Enum.Parse<SkillEffectTargetType>(element.InnerXml, true);
                                break;
                            case "active_level":
                                effect.ActiveLevel = int.Parse(element.InnerXml);
                                break;
                            case "acc_mod1":
                                effect.AccMod1 = int.Parse(element.InnerXml);
                                break;
                            case "acc_mod2":
                                effect.AccMod2 = int.Parse(element.InnerXml);
                                break;
                            case "critical_prob_mod1":
                                effect.CriticalProbMod1 = int.Parse(element.InnerXml);
                                break;
                            case "critical_prob_mod2":
                                effect.CriticalProbMod2 = int.Parse(element.InnerXml);
                                break;
                            case "critical_add_dmb_prob_mod1":
                                effect.CriticalAddDmgProbMod1 = int.Parse(element.InnerXml);
                                break;
                            case "critical_add_dmb_prob_mod2":
                                effect.CriticalAddDmgProbMod2 = int.Parse(element.InnerXml);
                                break;
                            case "basiclv":
                                effect.BasicLv = int.Parse(element.InnerXml);
                                break;
                            case "checktime":
                                effect.CheckTime = int.Parse(element.InnerXml);
                                break;
                            case "checkforchain":
                                effect.CheckForChain = int.Parse(element.InnerXml);
                                break;
                            case "cond_attack_dir":
                                effect.CondAttackDir = int.Parse(element.InnerXml);
                                break;
                            case "cond_attack_dir_prob1":
                                effect.CondAttackDirProb1 = int.Parse(element.InnerXml);
                                break;
                            case "cond_attack_dir_prob2":
                                effect.CondAttackDirProb2 = int.Parse(element.InnerXml);
                                break;
                            case "cond_preeffect":
                                var ids = element.InnerXml.Substring(1).Split('_');
                                effect.CondPreEffect = new int[ids.Length];
                                for (int j = 0; j < ids.Length; j++)
                                {
                                    effect.CondPreEffect[j] = int.Parse(ids[j]);
                                }
                                break;
                            case "cond_preeffect_prob1":
                                effect.CondPreEffectProb1 = int.Parse(element.InnerXml);
                                break;
                            case "cond_preeffect_prob2":
                                effect.CondPreEffectProb2 = int.Parse(element.InnerXml);
                                break;
                            case "cond_race":
                                var races = element.InnerXml.Trim().Replace("_", "").Split(',');
                                effect.CondRace = new Race[races.Length];
                                for (int j = 0; j < races.Length; j++)
                                {
                                    effect.CondRace[j] = Enum.Parse<Race>(races[j], true);
                                }
                                break;
                            case "cond_race_prob1":
                                effect.CondRaceProb1 = int.Parse(element.InnerXml);
                                break;
                            case "cond_race_prob2":
                                effect.CondRaceProb2 = int.Parse(element.InnerXml);
                                break;
                            case "cond_status":
                                effect.CondStatus = Enum.Parse<AbnormalState>(element.InnerXml.Replace("_", ""), true);
                                break;
                            case "cond_status_prob1":
                                effect.CondStatusProb1 = int.Parse(element.InnerXml);
                                break;
                            case "cond_status_prob2":
                                effect.CondStatusProb2 = int.Parse(element.InnerXml);
                                break;
                            case "hop_a":
                                effect.HopA = int.Parse(element.InnerXml);
                                break;
                            case "hop_b":
                                effect.HopB = int.Parse(element.InnerXml);
                                break;
                            case "hop_type":
                                effect.HopType = Enum.Parse<SkillEffectHopType>(element.InnerXml, true);
                                break;
                            default:
                                Regex r = new Regex(@"reserved(?<id>[0-9]+)", RegexOptions.Singleline);
                                string name;
                                Match m = r.Match(name = element.Name.ToLower().Substring(("effect" + i + "_").Length));
                                if (m.Success)
                                {
                                    effect.Reserveds[int.Parse(m.Result("${id}"))] = element.InnerXml;
                                }
                                break;
                        }
                    }
                    for (int j = 1; j < 3; j++)
                    {
                        IEnumerable<XmlElement> reservedsConds = effectElements.Where(elem => elem.Name.StartsWith("effect" + i + "_reserved_cond" + j));
                        foreach (var cond in reservedsConds)
                        {
                            switch (j)
                            {
                                case 1:
                                    if(cond.Name.ToLower().Contains("prob1"))
                                    {
                                        effect.ReservedCond1Prob1 = short.Parse(cond.InnerXml);
                                    }
                                    else if(cond.Name.ToLower().Contains("prob2"))
                                    {
                                        effect.ReservedCond1Prob2 = short.Parse(cond.InnerXml);
                                    }
                                    else
                                    {
                                        effect.ReservedCond1 = cond.InnerXml;
                                    }
                                    break;
                                case 2:
                                    if (cond.Name.ToLower().Contains("prob1"))
                                    {
                                        effect.ReservedCond2Prob1 = short.Parse(cond.InnerXml);
                                    }
                                    else if (cond.Name.ToLower().Contains("prob2"))
                                    {
                                        effect.ReservedCond2Prob2 = short.Parse(cond.InnerXml);
                                    }
                                    else
                                    {
                                        effect.ReservedCond2 = cond.InnerXml;
                                    }
                                    break;
                                default:
                                    break;
                            }
                        }
                    }
                    effect.InitializeEffectTemplate();
                    Effects.Add(effect);
                    OtherElements.RemoveAll(elem => elem.Name.StartsWith("effect" + i + "_"));
                }
            }
        }

        public bool CanUseSkill(SkillObject skill)
        {
            if (!CheckDelayId(skill.Effector))
            {
                return false;
            }
            if (!CheckRequiredWeapons(skill.Effector))
            {
                return false;
            }
            if (!CheckChain(skill))
            {
                return false;
            }
            if (!CheckStatus(skill.Effector))
            {
                return false;
            }
            return true;
        }
        bool CheckChain(SkillObject skill)
        {
            if (skill.Effector is PlayerObject)
            {
                var player = skill.Effector as PlayerObject;
                if (SelfChainCount > 0 || PrechainCategoryName != null)
                {
                    if (SelfChainCount > 0)
                    {
                        bool canUse = false;

                        if (PrechainCategoryName != null && player.SkillList.ChainSkillList.IsEnabled(PrechainCategoryName, ChainTime))
                        {
                            canUse = true;
                        }
                        if (player.SkillList.ChainSkillList.IsEnabled(ChainCategoryName, ChainTime))
                        {
                            canUse = true;
                        }
                        else if (PrechainCategoryName == null)
                        {
                            canUse = true;
                        }

                        if (!canUse)
                        {
                            return false;
                        }

                        if (SelfChainCount <= player.SkillList.ChainSkillList.GetChainCount(player, DelayId, ChainCategoryName))
                        {
                            return false;
                        }
                        else
                        {
                            skill.MultiCasting = true;
                        }
                    }
                    else if (PrechainCount > 0)
                    {
                        if (!player.SkillList.ChainSkillList.IsEnabled(PrechainCategoryName, ChainTime) ||
                            PrechainCount != player.SkillList.ChainSkillList.GetChainCount(player, DelayId, PrechainCategoryName))
                        {
                            return false;
                        }
                    }
                    else
                    {
                        if (!player.SkillList.ChainSkillList.IsEnabled(PrechainCategoryName, ChainTime))
                        {
                            return false;
                        }
                    }
                }
            }
            return true;
        }
        bool CheckStatus(ACreatureObject creature)
        {
            if (AllowUseFormCategory != TransformType.None && creature.CreatureController.TransformController.TransformType != AllowUseFormCategory)
            {
                return false;
            }
            switch (SelfFlyingRestriction)
            {
                case SelfFlyingRestriction.Ground:
                    if (!creature.IsInState(CreatureState.Flying)) return true;
                    return false;
                case SelfFlyingRestriction.Fly:
                    if (creature.IsInState(CreatureState.Flying)) return true;
                    return false;
                case SelfFlyingRestriction.All:
                    return true;
                default:
                    return false;
            }
        }
        bool CheckDelayId(ACreatureObject creature)
        {
            if (!(creature is PlayerObject))
            {
                return true;
            }
            var player = (PlayerObject)creature;
            return player.SkillList.IsDisabled(DelayId);
        }
        bool CheckRequiredWeapons(ACreatureObject creature)
        {
            if (!(creature is PlayerObject))
            {
                return true;
            }
            var player = (PlayerObject)creature;
            var mainWeapon = player.Equipment.MainHandWeapon;
            var subWeapon = player.Equipment.SubHandWeapon;

            bool hasRequired = false;

            if (RequiredLeftweapon == LeftWeaponType.Shield && (subWeapon?.Template.IsShield ?? true))
            {
                return false;
            }
            var mainWeaponType = mainWeapon?.Template.WeaponType ?? WeaponType.NoWeapon;
            var subWeaponType = subWeapon?.Template.WeaponType ?? WeaponType.NoWeapon;
            if (RequiredLeftweapon == LeftWeaponType.Dual && subWeaponType != mainWeaponType && subWeaponType != WeaponType.NoWeapon && mainWeaponType != WeaponType.NoWeapon)
            {
                return false;
            }
            if (Required2hSword != null && Required2hSword == true)
            {
                hasRequired = true;
                if (mainWeaponType == WeaponType.Sword2H) return true;
            }
            if (RequiredBook != null && RequiredBook == true)
            {
                hasRequired = true;
                if (mainWeaponType == WeaponType.Book) return true;
            }
            if (RequiredBow != null && RequiredBow == true)
            {
                hasRequired = true;
                if (mainWeaponType == WeaponType.Bow) return true;
            }
            if (RequiredCannon != null && RequiredCannon == true)
            {
                hasRequired = true;
                if (mainWeaponType == WeaponType.Cannon) return true;
            }
            if (RequiredDagger != null && RequiredDagger == true)
            {
                hasRequired = true;
                if (mainWeaponType == WeaponType.Dagger || subWeaponType == WeaponType.Dagger) return true;
            }
            if (RequiredGun != null && RequiredGun == true)
            {
                hasRequired = true;
                if (mainWeaponType == WeaponType.Revorver || subWeaponType == WeaponType.Revorver) return true;
            }
            if (RequiredHarp != null && RequiredHarp == true)
            {
                hasRequired = true;
                if (mainWeaponType == WeaponType.Harp) return true;
            }
            if (RequiredKeyBlade != null && RequiredKeyBlade == true)
            {
                hasRequired = true;
                if (mainWeaponType == WeaponType.KeyBlade) return true;
            }
            if (RequiredMace != null && RequiredMace == true)
            {
                hasRequired = true;
                if (mainWeaponType == WeaponType.Mace || subWeaponType == WeaponType.Mace) return true;
            }
            if (RequiredOrb != null && RequiredOrb == true)
            {
                hasRequired = true;
                if (mainWeaponType == WeaponType.Orb) return true;
            }
            if (RequiredPolearm != null && RequiredPolearm == true)
            {
                hasRequired = true;
                if (mainWeaponType == WeaponType.Polearm) return true;
            }
            if (RequiredRideRobot != null && RequiredRideRobot == true)
            {
                hasRequired = true;
                //if (player.IsRideRobot) return true; TODO
            }
            if (RequiredStaff != null && RequiredStaff == true)
            {
                hasRequired = true;
                if (mainWeaponType == WeaponType.Staff) return true;
            }
            if (RequiredSword != null && RequiredSword == true)
            {
                hasRequired = true;
                if (mainWeaponType == WeaponType.Sword || subWeaponType == WeaponType.Sword) return true;
            }
            return !hasRequired;
        }
    }
}
