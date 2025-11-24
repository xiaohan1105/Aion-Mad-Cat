using Common.Utilities;
using GameWorldServer.Model.AionObject.Effects;
using GameWorldServer.Model.AionObject.Items.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Attack.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Skills.Enums;
using GameWorldServer.Model.Stats;
using GameWorldServer.Model.Stats.Enums;
using System;
using System.Collections.Generic;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Attack.Model
{
    public sealed class AttackUtils
    {
        public static List<AttackResult> CalculatePhysicalAttackResult(ACreatureObject attacker, ACreatureObject attacked)
        {
            AttackStatus attackerStatus = AttackStatus.NormalHit;
            List<AttackResult> attackList = new List<AttackResult>();
            int damage = AttackCalculator.CalculateAttackDamage(attacker, attacked);

            AttackStatus mainHandStatus = CalculateMainHandResult(attacker, attacked, ref attackerStatus, damage, ref attackList);

            CalculateSubHandResult(attacker, attacked, mainHandStatus, ref attackList);

            attacked.ObserverController.CheckShieldStatus(attackList, attacker);

            return attackList;
        }
        public static List<AttackResult> CalculateMagicalAttackResult(ACreatureObject attacker, ACreatureObject attacked, MagicalElement elementStat)
        {
            List<AttackResult> attackList = new List<AttackResult>();
            int damage = AttackCalculator.CalculateAttackDamage(attacker, attacked, true, elementStat);

            AttackStatus status = CalculateMagicalStatus(attacker, attacked, 100, false);

            if (status.HasFlag(AttackStatus.Critical))
            {
                damage = (int)CalculateWeaponCritical(attacked, damage, attacker,((PlayerObject)attacker).Equipment.MainHandWeapon?.Template.WeaponType ?? WeaponType.NoWeapon, AttackType.Magical, 0);
            }

            if (damage <= 0)
            {
                damage = 1;
            }

            switch (status)
            {
                case AttackStatus.Resist:
                case AttackStatus.CriticalResist:
                    damage = 0;
                    break;
                default:
                    break;
            }

            attackList.Add(new AttackResult(damage, status));

            // calculate offhand damage TODO
            if (attacker is PlayerObject && ((PlayerObject)attacker).Equipment.SubHandWeapon != null) {
                int subHandDamage = AttackCalculator.CalculateAttackDamage(attacker, attacked, false, elementStat);

                AttackStatus subHandStatus = CalculateMagicalStatus(attacker, attacked, 100, false);
                if (subHandStatus == AttackStatus.Critical)
                {
                    subHandDamage = (int)CalculateWeaponCritical(attacked, subHandDamage, attacker,((PlayerObject)attacker).Equipment.SubHandWeapon.Template.WeaponType, AttackType.Magical, 0);
                }

                subHandDamage = (int)AttackCalculator.AdjustDamages(attacker, attacked, subHandDamage, elementStat, 0, false);

                if (subHandDamage <= 0)
                {
                    subHandDamage = 1;
                }

                switch (subHandStatus.GetBaseStatus())
                {
                    case AttackStatus.Resist:
                        subHandDamage = 0;
                        break;
                    default:
                        break;
                }

                attackList.Add(new AttackResult(subHandDamage, status));
            }

            attacked.ObserverController.CheckShieldStatus(attackList, attacker);

            return attackList;
        }
        public static int CalculateMagicalOverTimeSkillResult(ref SkillEffect effect, int skillDamage, int percSkillDamage, byte randomDamage, int accMod, int criticalProbMod2, int critAddDmb, MagicalElement elemental)
        {
            int damage = 0;
            int bonus = 0;
            int baseAttack = effect.Effector.CreatureStats.MainHandMagicalAttack.Base;

            damage += skillDamage;
            damage = (int)(damage + baseAttack * percSkillDamage / 100f);

            AttackCalculator.CalculateMagicalSkillDamage(effect.Effector, effect.Effected, damage, bonus, elemental, true, true, false);

            AttackStatus status = CalculateMagicalStatus(effect.Effector, effect.Effected, criticalProbMod2, true);

            if (status.IsCritical())
            {
                if (effect.Effector is PlayerObject)
                {
                    var weaponType = ((PlayerObject)effect.Effector).Equipment.MainHandWeapon?.Template.WeaponType ?? WeaponType.NoWeapon;
                    damage = (int)CalculateWeaponCritical(effect.Effected, damage, effect.Effector, weaponType, AttackType.Magical, critAddDmb);
                }
                else
                {
                    damage = (int)CalculateWeaponCritical(effect.Effected, damage, effect.Effector, WeaponType.NoWeapon, AttackType.Magical, critAddDmb);
                }
            }

            return damage;
        }
        public static void CalculateSpellResult(ref SkillEffect effect, int skillDamage, int percSkillDamage, int bonusDamage, byte randomDamage, int accMod, int criticalProbMod2, int critAddDmb, MagicalElement elemental, bool noReduct = false)
        {
            int damage = 0;
            int bonus = 0;
            int baseAttack = effect.Effector.CreatureStats.MainHandMagicalAttack.Base;
            float multiplier = effect.Effector.ObserverController.DamageMultiplier(effect.SkillTemplate.Type == SkillType.Physical);

            damage += skillDamage;
            damage = (int)(damage + bonusDamage + baseAttack * percSkillDamage / 100f);

            damage = (int)(AttackCalculator.CalculateMagicalSkillDamage(effect.Effector, effect.Effected, damage, bonus, elemental, true, true, noReduct) * multiplier);

            AttackStatus status = CalculateMagicalStatus(effect.Effector, effect.Effected, criticalProbMod2, true);

            if (status.IsCritical())
            {
                if (effect.Effector is PlayerObject)
                {
                    var weaponType = ((PlayerObject)effect.Effector).Equipment.MainHandWeapon?.Template.WeaponType ?? WeaponType.NoWeapon;
                    damage = (int)CalculateWeaponCritical(effect.Effected, damage, effect.Effector, weaponType, AttackType.Magical, critAddDmb);
                }
                else
                {
                    damage = (int)CalculateWeaponCritical(effect.Effected, damage, effect.Effector, WeaponType.NoWeapon, AttackType.Magical, critAddDmb);
                }
            }

            CalculateEffectResult(ref effect, damage, status, HitType.MagicalHit);
        }

        public static AttackStatus CalculateMagicalStatus(ACreatureObject attacker, ACreatureObject attacked, int criticalProb, bool isSkill)
        {
            if (!isSkill)
            {
                if (AttackCalculator.CalculateMagicalResistRate(attacker, attacked, 0))
                {
                    return AttackStatus.Resist;
                }
            }

            if (AttackCalculator.CalculateMagicalCriticalRate(attacker, attacked, criticalProb))
            {
                return AttackStatus.Critical;
            }

            return AttackStatus.NormalHit;
        }

        private static AttackStatus CalculateMainHandResult(ACreatureObject attacker, ACreatureObject attacked, ref AttackStatus attackerStatus, int damage, ref List<AttackResult> attackList)
        {
            AttackStatus mainHandStatus = attackerStatus;
            if (mainHandStatus == AttackStatus.NormalHit)
            {
                mainHandStatus = CalculatePhysicalStatus(attacker, attacked, true);
            }

            int mainHandHits = Utility.Random.Next(1, 3);
            SplitPhysicalDamage(attacker, attacked, mainHandHits, damage, mainHandStatus, ref attackList);
            return mainHandStatus;
        }

        private static void CalculateSubHandResult(ACreatureObject attacker, ACreatureObject attacked, AttackStatus mainHandStatus, ref List<AttackResult> attackList)
        {
            AttackStatus subHandStatus = mainHandStatus.GetSubHandStatus();
            if (attacker is PlayerObject && ((PlayerObject)attacker).Equipment.SubHandWeapon != null)
            {
                var weapon = ((PlayerObject)attacker).Equipment.SubHandWeapon;
                int damage = AttackCalculator.CalculateAttackDamage(attacker, attacked, false);
                SplitPhysicalDamage(attacker, attacked, Utility.Random.Next(1, weapon.Template.HitCount + 1), damage, subHandStatus, ref attackList);
            }
        }

        private static void SplitPhysicalDamage(ACreatureObject attacker, ACreatureObject attacked, int hitCount, int damage, AttackStatus status, ref List<AttackResult> attackList)
        {
            switch (status)
            {
                case AttackStatus.Block:
                case AttackStatus.OffHandBlock:
                case AttackStatus.CriticalBlock:
                case AttackStatus.OffHandCriticalBlock:
                    int reduce = 10;
                    damage -= reduce;
                    break;
                case AttackStatus.Dodge:
                case AttackStatus.OffHandDodge:
                case AttackStatus.CriticalDodge:
                case AttackStatus.OffHandCriticalDodge:
                    damage = 0;
                    break;
                case AttackStatus.Parry:
                case AttackStatus.OffHandParry:
                case AttackStatus.CriticalParry:
                case AttackStatus.OffHandCriticalParry:
                    damage = (int)(damage * 0.6);
                    break;
                default:
                    break;
            }


            if (damage < 1)
            {
                damage = 0;
            }

            int firstHit = (int)(damage * (1f - 0.1f * (hitCount - 1)));
            int otherHits = (int)Math.Round(damage * 0.1f);
            for (int i = 0; i < hitCount; i++)
            {
                int dmg = i == 0 ? firstHit : otherHits;
                attackList.Add(new AttackResult(dmg, status, HitType.PhysicalHit));
            }
        }

        public static AttackStatus CalculatePhysicalStatus(ACreatureObject attacker, ACreatureObject attacked, bool isMainHand)
        {
            return CalculatePhysicalStatus(attacker, attacked, isMainHand, 0, 100, false, false);
        }

        public static AttackStatus CalculatePhysicalStatus(ACreatureObject attacker, ACreatureObject attacked, bool isMainHand, int accMod, int criticalProb, bool isSkill, bool cannotMiss)
        {
            AttackStatus status = AttackStatus.NormalHit;
            if (!isMainHand)
            {
                status = AttackStatus.OffHandNormalHit;
            }
            //Always hit
            if (attacker.ObserverController.CheckAttackerHitStatus(status))
                goto CritCalc;

            AttackCalculator.CalculatePhysicalDodgeRate(attacker, attacked, accMod);
            AttackCalculator.CalculatePhysicalParryRate(attacker, attacked);
            AttackCalculator.CalculatePhysicalBlockRate(attacker, attacked);

            CritCalc:
            if (AttackCalculator.CalculatePhysicalCriticalRate(attacker, attacked, isMainHand, criticalProb, isSkill))
            {
                switch (status)
                {
                    case AttackStatus.Block:
                        if (isMainHand)
                            status = AttackStatus.CriticalBlock;
                        else
                            status = AttackStatus.OffHandCriticalBlock;
                        break;
                    case AttackStatus.Parry:
                        if (isMainHand)
                            status = AttackStatus.CriticalParry;
                        else
                            status = AttackStatus.OffHandCriticalParry;
                        break;
                    case AttackStatus.Dodge:
                        if (isMainHand)
                            status = AttackStatus.CriticalDodge;
                        else
                            status = AttackStatus.OffHandCriticalDodge;
                        break;
                    default:
                        if (isMainHand)
                            status = AttackStatus.Critical;
                        else
                            status = AttackStatus.OffHandCritical;
                        break;
                }
            }

            return status;
        }
        public static void CalculateSkillResult(ref SkillEffect effect, int skillDamage, int percSkillDamage, int bonusDamage, byte randomDamageType, int accMod, int criticalProbMod2, int critAddDmg, MagicalElement magicalElement)
        {
            int damage = 0;
            int baseAttack = 0;
            AttackType attackType = AttackType.Physical;
            HitType hitType = HitType.Skill;
            switch (effect.SkillTemplate.Type)
            {
                case SkillType.Physical:
                    damage = AttackCalculator.CalculatePhysicalAttackDamage(effect.Effector, effect.Effected, true);
                    baseAttack = effect.Effector.CreatureStats.MainHandPhysicalAttack.Base;
                    attackType = AttackType.Physical;
                    hitType = HitType.PhysicalHit;
                    break;
                case SkillType.Magical:
                    damage = AttackCalculator.CalculateMagicalAttackDamage(effect.Effector, effect.Effected, true, magicalElement);
                    baseAttack = effect.Effector.CreatureStats.MainHandMagicalAttack.Base;
                    attackType = AttackType.Magical;
                    hitType = HitType.MagicalHit;
                    break;
                default:
                    break;
            }

            damage += skillDamage;
            damage = (int)(damage + bonusDamage + baseAttack * percSkillDamage / 100f);

            //TODO bonus damage pl. Stun is + 70 dmg

            damage = (int)AttackCalculator.AdjustDamages(effect.Effector, effect.Effected, damage, magicalElement, 0, true);//TODO Pvp Damage

            damage = (int)MathF.Round(effect.Effector.ObserverController.DamageMultiplier(effect.SkillTemplate.Type == SkillType.Physical) * damage);

            int randomChance = Utility.Random.Next(100);
            switch (randomDamageType)
            {
                case 1:
                    if (randomChance <= 40)
                    {
                        damage /= 2;
                    }
                    else if (randomChance <= 70)
                    {
                        damage = (int)(damage * 1.5f);
                    }
                    break;
                case 2:
                    if (randomChance <= 25)
                    {
                        damage *= 3;
                    }
                    break;
                case 6:
                    if (randomChance <= 30)
                    {
                        damage *= 2;
                    }
                    break;
                default:
                    break;
            }

            AttackStatus status = AttackStatus.None;

            switch (effect.SkillTemplate.Type)
            {
                case SkillType.Physical:
                    status = CalculatePhysicalStatus(effect.Effector, effect.Effected, true, accMod, criticalProbMod2, true, false);
                    break;
                case SkillType.Magical:
                    status = CalculateMagicalStatus(effect.Effector, effect.Effected, criticalProbMod2, true);
                    break;
                default:
                    break;
            }

            switch (status.GetBaseStatus())
            {
                case AttackStatus.Parry:
                    damage = (int)(damage * 0.6f);
                    break;
                case AttackStatus.Block:
                    int reduce;
                    if (effect.Effected is PlayerObject player && player.Equipment.HasShield)
                    {
                        var shield = player.Equipment.Shield;

                        reduce = effect.Effected.CreatureStats.GetStat(StatType.DamageReduce, shield.Template.DamageReduce).Value;

                        if (shield.Template.ReduceMax > 0 && shield.Template.ReduceMax < reduce)
                        {
                            reduce = shield.Template.ReduceMax;
                        }
                    }
                    else
                    {
                        reduce = effect.Effected.CreatureStats.GetStat(StatType.DamageReduce).Value;
                    }
                    damage -= reduce;
                    break;
            }

            if (status.IsCritical())
            {
                if (effect.Effector is PlayerObject player)
                {
                    var weaponType = player.Equipment.MainHandWeapon?.Template.WeaponType ?? WeaponType.NoWeapon;
                    damage = (int)CalculateWeaponCritical(effect.Effected, damage, effect.Effector, weaponType, attackType, critAddDmg);
                }
                else
                {
                    damage = (int)CalculateWeaponCritical(effect.Effected, damage, effect.Effector, WeaponType.NoWeapon, attackType, critAddDmg);
                }
            }

            if (damage < 0) damage = 0;

            CalculateEffectResult(ref effect, damage, status, hitType);
        }

        private static void CalculateEffectResult(ref SkillEffect effect, int damage, AttackStatus status, HitType hitType)
        {
            AttackResult attackResult = new AttackResult(damage, status, hitType);

            effect.Value = attackResult.Damage;
            effect.AttackStatus = attackResult.AttackStatus;
            //TODO Anything
        }

        private static float CalculateWeaponCritical(ACreatureObject effected, int damage, ACreatureObject effector, WeaponType weaponType, AttackType type, int critAddDmb)
        {
            float coeficient = 2f;
            switch (weaponType)
            {
                case WeaponType.Revorver:
                case WeaponType.Dagger:
                    coeficient = 2.3f;
                    break;
                case WeaponType.Sword:
                    coeficient = 2.2f;
                    break;
                case WeaponType.Mace:
                    coeficient = 2f;
                    break;
                case WeaponType.Polearm:
                case WeaponType.Sword2H:
                    coeficient = 1.8f;
                    break;
                case WeaponType.Staff:
                case WeaponType.Bow:
                    coeficient = 1.7f;
                    break;
                case WeaponType.NoWeapon:
                    break;
                default:
                    coeficient = 1.5f;
                    break;
            }

            if (type == AttackType.Magical)
            {
                coeficient = 1.5f;
            }

            if (effected is PlayerObject)
            {
                int fortitude;
                if (type == AttackType.Physical)
                {
                    fortitude = ((PlayerObject)effected).PlayerStats.PhysicalCriticalDamageReduce.Value;
                }
                else
                {
                    fortitude = ((PlayerObject)effected).PlayerStats.MagicalCriticalDamageReduce.Value;
                }
                coeficient -= MathF.Round(fortitude / 1000f);
            }

            coeficient += critAddDmb / 100f;

            damage = (int)MathF.Round(damage * coeficient);

            return damage;
        }

        public static int CalculateMagicalOverTimeSkillResult(SkillEffect effect, int skillDamage, MagicalElement element, int position, bool useMagicBoost, int criticalProb, int critAddDmg)
        {

            int damage = (int)Math.Round(AttackCalculator.CalculateMagicalSkillDamage(effect.Effector, effect.Effected, skillDamage, 0, element, useMagicBoost, true, true));

            AttackStatus status = effect.AttackStatus;
            // calculate attack status only if it has not been forced already
            if (status == AttackStatus.NormalHit && position == 1)
            {
                status = CalculateMagicalStatus(effect.Effector, effect.Effected, criticalProb, true);
            }
            switch (status)
            {
                case AttackStatus.Critical:
                    if (effect.Effector is PlayerObject)
                    {
                        var weaponType = ((PlayerObject)effect.Effector).Equipment.MainHandWeapon?.Template.WeaponType ?? WeaponType.NoWeapon;
                        damage = (int)CalculateWeaponCritical(effect.Effected, damage, effect.Effector, weaponType, AttackType.Magical, critAddDmg);
                    }
                    else
                    {
                        damage = (int)CalculateWeaponCritical(effect.Effected, damage, null, WeaponType.NoWeapon, AttackType.Magical, critAddDmg);
                    }
                    break;
                default:
                    break;
            }
            if (damage <= 0)
            {
                damage = 1;
            }
            return damage;
        }

    }
}
