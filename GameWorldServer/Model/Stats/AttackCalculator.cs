using Common.Utilities;
using GameWorldServer.Model.AionObject.Items;
using GameWorldServer.Model.AionObject.Items.Containers;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Attack.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Stats.Enums;
using GameWorldServer.Network.Aion.Server;
using System;

namespace GameWorldServer.Model.Stats
{
    public class AttackCalculator
    {
        public static int CalculateAttackDamage(ACreatureObject attacker, ACreatureObject target, bool isMainHand = true, MagicalElement magicalElement = MagicalElement.None)
        {
            int resultDamage;

            if (magicalElement == MagicalElement.None)
            {
                resultDamage = CalculatePhysicalAttackDamage(attacker, target, isMainHand);
            }
            else
            {
                resultDamage = CalculateMagicalAttackDamage(attacker, target, isMainHand, magicalElement);
            }

            resultDamage = (int)AdjustDamages(attacker, target, resultDamage, magicalElement, 0, true);

            //if (target instanceof Npc) {
            //	return target.getAi2().modifyDamage(resultDamage);
            //}
            //if (attacker instanceof Npc) {
            //	return attacker.getAi2().modifyOwnerDamage(resultDamage);
            //}

            return resultDamage;
        }

        public static float AdjustDamages(ACreatureObject attacker, ACreatureObject target, float resultDamage, MagicalElement magicalElement, int pvpDamage, bool useMovement)
        {
            if (attacker.IsPvpTarget(target))
            {
                float pvpAttackBonus = attacker.CreatureStats.GetStat(StatType.PvPAttackRatio).Value;
                float pvpDefenceBonus = target.CreatureStats.GetStat(StatType.PvPDefendRatio).Value;
                pvpAttackBonus += attacker.CreatureStats.GetStat(StatType.HiddenPvPAttackRatio).Value;
                pvpDefenceBonus += attacker.CreatureStats.GetStat(StatType.HiddenPvPDefendRatio).Value;
                switch (magicalElement)
                {
                    case MagicalElement.None:
                        pvpAttackBonus += attacker.CreatureStats.GetStat(StatType.PvPAttackRatioPhysical).Value;
                        pvpAttackBonus += attacker.CreatureStats.GetStat(StatType.HiddenPvPAttackRatioPhysical).Value;
                        pvpDefenceBonus += attacker.CreatureStats.GetStat(StatType.PvPDefendRatioPhysical).Value;
                        pvpDefenceBonus += attacker.CreatureStats.GetStat(StatType.HiddenPvPDefendRatioPhysical).Value;
                        break;
                    case MagicalElement.Fire:
                    case MagicalElement.Water:
                    case MagicalElement.Air:
                    case MagicalElement.Earth:
                    case MagicalElement.Light:
                    case MagicalElement.Dark:
                        pvpAttackBonus += attacker.CreatureStats.GetStat(StatType.PvPAttackRatioMagical).Value;
                        pvpAttackBonus += attacker.CreatureStats.GetStat(StatType.HiddenPvPAttackRatioMagical).Value;
                        pvpDefenceBonus += attacker.CreatureStats.GetStat(StatType.PvPDefendRatioMagical).Value;
                        pvpDefenceBonus += attacker.CreatureStats.GetStat(StatType.HiddenPvPDefendRatioMagical).Value;
                        break;
                    default:
                        break;
                }
                pvpAttackBonus *= 0.001f;
                pvpDefenceBonus *= 0.001f;
                resultDamage = (int)Math.Round(resultDamage + resultDamage * pvpAttackBonus - resultDamage * pvpDefenceBonus);
                resultDamage = (int)(resultDamage * (1f - NpcLevelDiffMod(target.Level - attacker.Level, 0)));
            }
            else if (attacker.IsPveTarget(target))
            {
                float pveAttackBonus = attacker.CreatureStats.GetStat(StatType.PvEAttackRatio).Value;
                float pveDefenceBonus = target.CreatureStats.GetStat(StatType.PvEDefendRatio).Value;
                pveAttackBonus += attacker.CreatureStats.GetStat(StatType.HiddenPvEAttackRatio).Value;
                pveDefenceBonus += attacker.CreatureStats.GetStat(StatType.HiddenPvEDefendRatio).Value;
                switch (magicalElement)
                {
                    case MagicalElement.None:
                        pveAttackBonus += attacker.CreatureStats.GetStat(StatType.PvEAttackRatioPhysical).Value;
                        pveAttackBonus += attacker.CreatureStats.GetStat(StatType.HiddenPvEAttackRatioPhysical).Value;
                        pveDefenceBonus += attacker.CreatureStats.GetStat(StatType.PvEDefendRatioPhysical).Value;
                        pveDefenceBonus += attacker.CreatureStats.GetStat(StatType.HiddenPvEDefendRatioPhysical).Value;
                        break;
                    case MagicalElement.Fire:
                    case MagicalElement.Water:
                    case MagicalElement.Air:
                    case MagicalElement.Earth:
                    case MagicalElement.Light:
                    case MagicalElement.Dark:
                        pveAttackBonus += attacker.CreatureStats.GetStat(StatType.PvEAttackRatioMagical).Value;
                        pveAttackBonus += attacker.CreatureStats.GetStat(StatType.HiddenPvEAttackRatioMagical).Value;
                        pveDefenceBonus += attacker.CreatureStats.GetStat(StatType.PvEDefendRatioMagical).Value;
                        pveDefenceBonus += attacker.CreatureStats.GetStat(StatType.HiddenPvEDefendRatioMagical).Value;
                        break;
                    default:
                        break;
                }
                pveAttackBonus *= 0.001f;
                pveDefenceBonus *= 0.001f;
                resultDamage = (int)Math.Round(resultDamage + resultDamage * pveAttackBonus - resultDamage * pveDefenceBonus);
                resultDamage = (int)(resultDamage * (1f - NpcLevelDiffMod(target.Level - attacker.Level, 0)));
            }
            else
            {
                resultDamage = (int)(resultDamage * (1f - NpcLevelDiffMod(target.Level - attacker.Level, 0)));
            }
            if (useMovement)
            {
                resultDamage = (int)MovementDamageBonus(attacker, resultDamage);
            }
            return resultDamage;
        }

        public static bool CalculateMagicalCriticalRate(ACreatureObject attacker, ACreatureObject attacked, int criticalProb)
        {
            int critical = attacker.CreatureStats.MagicalCritical.Value;

            // add critical Prob
            critical = (int)(critical * criticalProb / 100f);

            double criticalRate;

            if (critical <= 440)
            {
                criticalRate = critical * 0.1f;
            }
            else if (critical <= 600)
            {
                criticalRate = 440 * 0.1f + (critical - 440) * 0.05f;
            }
            else
            {
                criticalRate = 440 * 0.1f + 160 * 0.05f + (critical - 600) * 0.02f;
            }

            if (attacked is PlayerObject)
            {
                int fortitude = ((PlayerObject)attacked).PlayerStats.MagicalCriticalReduceRate.Value;
                criticalRate -= MathF.Round(fortitude / 1000f);
            }

            return Utility.Random.Next(100) < criticalRate;
        }

        public static float CalculateMagicalSkillDamage(ACreatureObject attacker, ACreatureObject attacked, int baseDamages, int bonus, MagicalElement elemental, bool useMagicBoost, bool useKnowledge, bool noReduce)
        {
            int magicBoost = useMagicBoost ? attacker.CreatureStats.MagicalSkillBoost.Value : 0;
            int magicBoostResist = attacked.CreatureStats.MagicalSkillBoostResist.Value;
            int magicDefend = attacked.CreatureStats.MagicalDefend.Value;
            int knowledge = useKnowledge ? attacker.CreatureStats.Knowledge.Value : 100;
            magicBoost = magicBoost - magicBoostResist;

            float damages = baseDamages * (knowledge / 100f + magicBoost / 1000f) + bonus;

            if (!noReduce)
            {
                float elementalDef = MovementModifier(attacked, elemental.GetResistStat(), attacked.CreatureStats.GetStat(elemental.GetResistStat()).Value);
                damages = (int)MathF.Round(damages * (1 - elementalDef / 1250f));
                damages -= attacked.CreatureStats.MagicalDefend.Value;
            }

            damages = AdjustDamages(attacker, attacked, damages, elemental, 0, false);

            if (damages < 0) damages = 1;

            return MathF.Round(damages);
        }

        public static bool CalculateMagicalResistRate(ACreatureObject attacker, ACreatureObject attacked, int accMod)
        {
            if (!attacker.ObserverController.CheckAttackerStatus(AttackStatus.Resist)) return false;

            int attackerLevel = attacker.Level;
            int targetLevel = attacked.Level;

            float accuracy = attacker.CreatureStats.MagicalAccuracy.Value;
            float resist = attacked.CreatureStats.MagicalResist.Value;

            if (attacker.IsPvpTarget(attacked))
            {
                accuracy += attacker.CreatureStats.GetStat(StatType.PvPMagicalHitAccuracy).Value;
                accuracy += attacker.CreatureStats.GetStat(StatType.HiddenPvPMagicalHitAccuracy).Value;
                resist += attacked.CreatureStats.GetStat(StatType.PvPMagicalResist).Value;
                resist += attacked.CreatureStats.GetStat(StatType.HiddenPvPMagicalResist).Value;
                resist += attacked.CreatureStats.GetStat(StatType.AllResist).Value;
            }

            if (targetLevel - attackerLevel > 2)
            {
                resist += (targetLevel - attackerLevel - 2) * 100f;
            }

            int resistRate = (int)(resist - accuracy);

            // if MR < MA - never resist
            if (resistRate <= 0)
            {
                resistRate = 1;// its 0.1% because its min possible
            }

            if (resistRate > 500)
            {
                resistRate = 500;
            }

            return Utility.Random.Next(1000) < resistRate;
        }

        private static float MovementDamageBonus(ACreatureObject attacker, float resultDamage)
        {
            if (!(attacker is PlayerObject))
            {
                return resultDamage;
            }
            PlayerObject player = (PlayerObject)attacker;
            int h = player.MoveController.MovementHeading;
            if (h < 0)
            {
                return resultDamage;
            }
            switch (h)
            {
                case 7:
                case 0:
                case 1:
                    resultDamage = (int)(resultDamage * 1.1f);
                    break;
                case 6:
                case 2:
                    resultDamage = (int)(resultDamage - resultDamage * 0.2f);
                    break;
                case 5:
                case 4:
                case 3:
                    resultDamage = (int)(resultDamage - resultDamage * 0.2f);
                    break;
            }
            return resultDamage;
        }

        public static int CalculateMagicalAttackDamage(ACreatureObject attacker, ACreatureObject target, bool isMainhand, MagicalElement magicalElement)
        {
            CreatureStat mAttack;
            if (isMainhand)
            {
                mAttack = attacker.CreatureStats.MainHandMagicalAttack;
            }
            else
            {
                mAttack = ((PlayerObject)attacker).PlayerStats.SubHandMagicalAttack;
            }

            float resultDamage = mAttack.Value;

            if (attacker is PlayerObject)
            {
                PlayerEquipment equipment = ((PlayerObject)attacker).Equipment;

                ItemObject weapon;
                if (isMainhand)
                {
                    weapon = equipment.MainHandWeapon;
                }
                else
                {
                    weapon = equipment.SubHandWeapon;
                }

                if (weapon != null)
                {
                    int totalMin = weapon.Template.MinDamage;
                    int totalMax = weapon.Template.MaxDamage;

                    float knowledge = attacker.CreatureStats.Knowledge.Value * 0.01f;
                    int diff = (int)Math.Round((totalMax - totalMin) * knowledge / 2);
                    resultDamage = mAttack.Bonus + MovementModifier(attacker, StatType.MagicalAttack, mAttack.Base);
                    resultDamage += Utility.Random.Next(-diff, diff);

                    if (attacker.IsInState(CreatureState.Powershard))
                    {

                    }
                }
            }
            float elementalDef = MovementModifier(target, magicalElement.GetResistStat(), target.CreatureStats.GetStat(magicalElement.GetResistStat()).Value);
            resultDamage = (float)Math.Round(resultDamage * (1 - elementalDef / 1300f));
            resultDamage -= target.CreatureStats.MagicalDefend.Value;

            if (resultDamage <= 0)
            {
                resultDamage = 1;
            }

            return (int)Math.Round(resultDamage);
        }

        public static int CalculatePhysicalAttackDamage(ACreatureObject attacker, ACreatureObject target, bool isMainhand)
        {
            CreatureStat pAttack;
            if (isMainhand)
            {
                pAttack = attacker.CreatureStats.MainHandPhysicalAttack;
            }
            else
            {
                pAttack = ((PlayerObject)attacker).PlayerStats.SubHandPhysicalAttack;
            }
            float resultDamage = pAttack.Value;
            float baseDamage = pAttack.Base;
            int totalMin = 16;
            int totalMax = 20;
            if (attacker is NpcObject npc)
            {
                totalMin = npc.NpcTemplate.MinDamage;
                totalMax = npc.NpcTemplate.MaxDamage;

                float strength = attacker.CreatureStats.Strength.Value * 0.01f;
                int diff = (int)Math.Round((totalMax - totalMin) * strength / 2);
                resultDamage = pAttack.Bonus + baseDamage;
                resultDamage += Utility.Random.Next(-diff, diff);
            }
            else if (attacker is PlayerObject player)
            {
                PlayerEquipment equipment = player.Equipment;

                ItemObject weapon;
                if (isMainhand)
                {
                    weapon = equipment.MainHandWeapon;
                }
                else
                {
                    weapon = equipment.SubHandWeapon;
                }

                if (weapon != null)
                {
                    totalMin += weapon.Template.MinDamage;
                    totalMax += weapon.Template.MaxDamage;

                    float strength = attacker.CreatureStats.Strength.Value * 0.01f;
                    int diff = (int)Math.Round((totalMax - totalMin) * strength / 2);
                    resultDamage = pAttack.Bonus + baseDamage;

                    // adjust with value from WeaponDualEffect
                    // it makes lower cap of damage lower, so damage is more random on offhand
                    int negativeDiff = diff;
                    if (!isMainhand)
                    {
                        //negativeDiff = (int)Math.Round((200 - ((PlayerCharacter)attacker).getDualEffectValue()) * 0.01 * diff);
                    }

                    resultDamage += Utility.Random.Next(-negativeDiff, diff);

                    if (attacker.IsInState(CreatureState.Powershard))
                    {

                    }
                }
                else
                {
                    float strength = attacker.CreatureStats.Strength.Value * 0.01f;
                    int diff = (int)Math.Round((totalMax - totalMin) * strength / 2);
                    resultDamage = pAttack.Bonus + baseDamage;
                    resultDamage += Utility.Random.Next(-diff, diff);
                }
            }
            else
            {
                int rnd = (int)(resultDamage * 0.25);
                resultDamage += Utility.Random.Next(-rnd, rnd);
            }

            // subtract defense
            float pDef = target.CreatureStats.PhysicalDefend.Bonus + MovementModifier(target, StatType.PhysicalDefend, target.CreatureStats.PhysicalDefend.Base);
            resultDamage -= pDef * 0.10f;

            if (resultDamage <= 0)
            {
                resultDamage = 1;
            }

            return (int)Math.Round(resultDamage);
        }

        private static int MovementModifier(ACreatureObject target, StatType stat, int value)
        {
            if (!(target is PlayerObject))
            {
                return value;
            }

            PlayerObject player = (PlayerObject)target;
            int h = player.MoveController.MovementHeading;
            // 7 0 1
            // \ | /
            // 6-o-2
            // / | \
            // 5 4 3
            switch (h)
            {
                case 0:
                case 1:
                case 7:
                    switch (stat)
                    {
                        case StatType.EdWater:
                        case StatType.EdAir:
                        case StatType.EdFire:
                        case StatType.EdEarth:
                        case StatType.EdDark:
                        case StatType.EdLight:
                        case StatType.PhysicalDefend:
                            return (int)(value * 0.8f);
                        default:
                            break;
                    }
                    break;
                case 2:
                case 6:
                    switch (stat)
                    {
                        case StatType.Dodge:
                        case StatType.PvPDodge:
                        case StatType.HiddenPvPDodge:
                            return value + 300;
                        case StatType.Speed:
                            return (int)(value * 0.8f);
                        default:
                            break;
                    }
                    break;
                case 3:
                case 4:
                case 5:
                    switch (stat)
                    {
                        case StatType.Parry:
                        case StatType.PvPParry:
                        case StatType.HiddenPvPParry:
                        case StatType.Block:
                        case StatType.PvPBlock:
                        case StatType.HiddenPvPBlock:
                            return value + 500;
                        case StatType.Speed:
                            return (int)(value * 0.6f);
                        default:
                            break;
                    }
                    break;
                default:
                    return value;
            }
            return value;
        }

        public static bool CalculatePhysicalCriticalRate(ACreatureObject attacker, ACreatureObject attacked, bool isMainHand, int criticalProb, bool isSkill)
        {
            int critical = attacker.CreatureStats.PhysicalCritical.Value;

            // check one time boost skill critical

            // add critical Prob
            critical = (int)(critical * criticalProb / 100f);

            float criticalRate;

            if (critical <= 440)
            {
                criticalRate = critical * 0.1f;
            }
            else if (critical <= 600)
            {
                criticalRate = 440 * 0.1f + (critical - 440) * 0.05f;
            }
            else
            {
                criticalRate = 440 * 0.1f + 160 * 0.05f + (critical - 600) * 0.02f;
            }

            if (attacked is PlayerObject)
            {
                int fortitude = ((PlayerObject)attacked).PlayerStats.PhysicalCriticalReduceRate.Value;
                criticalRate -= MathF.Round(fortitude / 1000f);
            }

            return Utility.Random.Next(100) < criticalRate;
        }

        public static bool CalculatePhysicalBlockRate(ACreatureObject attacker, ACreatureObject attacked)
        {
            if (attacked.ObserverController.CheckAttackStatus(AttackStatus.Block)) return true;

            float baseEvasion = MathF.Floor(3.1f * attacked.CreatureStats.Agility.Value - 248 + 12.4f + attacked.Level);
            float accuracy = attacker.CreatureStats.PhysicalAccuracy.Value;//TODO ACCURACY
            float block = attacked.CreatureStats.Block.Bonus + MovementModifier(attacked, StatType.Block, attacked.CreatureStats.Block.Base);


            float blockRate = block - accuracy;
            // blockRate = blockRate*0.6f+50;
            if (blockRate > 500)
            {
                blockRate = 500;
            }
            return Utility.Random.Next(1000) < blockRate;
        }

        public static bool CalculatePhysicalParryRate(ACreatureObject attacker, ACreatureObject attacked)
        {
            if (attacked.ObserverController.CheckAttackStatus(AttackStatus.Parry)) return true;

            float accuracy = attacker.CreatureStats.Parry.Value;//TODO ACCURACY
            float parry = attacked.CreatureStats.Parry.Bonus + MovementModifier(attacked, StatType.Parry, attacked.CreatureStats.Parry.Base);


            return CalculatePhysicalDodge(parry - accuracy, 400);
        }

        public static bool CalculatePhysicalDodgeRate(ACreatureObject attacker, ACreatureObject attacked, int accMod)
        {
            if (attacker.ObserverController.CheckAttackerStatus(AttackStatus.Dodge) || attacked.ObserverController.CheckAttackStatus(AttackStatus.Dodge)) return true;

            float accuracy = attacker.CreatureStats.PhysicalAccuracy.Value + accMod;
            float dodge = attacked.CreatureStats.Dodge.Bonus + MovementModifier(attacked, StatType.Dodge, attacked.CreatureStats.Dodge.Base);

            float dodgeRate = dodge - accuracy;
            if (attacked is NpcObject)
            {
                int levelDiff = attacked.Level - attacker.Level;
                dodgeRate *= 1 + NpcLevelDiffMod(levelDiff, 0);
            }

            return CalculatePhysicalDodge(dodgeRate, 300);
        }

        public static void CalculateFallDamage(ACreatureObject creature, float distance, bool stoped)
        {
            if (distance >= 200 || !stoped)
            {
                creature.MoveController.OnStopMove();
                if(creature is PlayerObject)
                {
                    ((PlayerObject)creature).PlayerMoveController.StopGliding(false);
                }
                creature.CreatureStats.ReduceHealthPoint(creature.CreatureStats.HealthPoint + 1, creature);
            } 
            else if (distance >= 200)
            {
                float dmgPerMeter = creature.CreatureStats.MaxHealthPoint.Value * 1f / 100f;
                int damage = (int)(distance * dmgPerMeter);
                creature.CreatureStats.ReduceHealthPoint(damage, creature);
                creature.ObserverController.NotifyAttackedObservers(creature);
                creature.SendPacketNearbyObjects(new SP_AttackStatus(creature, creature, -damage, StatAction.FallDamage));
            }
        }

        static bool CalculatePhysicalDodge(float diff, int upperCap)
        {
            diff = diff * 0.6f + 50f;
            if (diff > upperCap)
            {
                diff = upperCap;
            }
            return Utility.Random.Next(1000) < diff;
        }

        static float NpcLevelDiffMod(int levelDiff, int v)
        {
            switch (levelDiff)
            {
                case 3:
                    return 0.1f;
                case 4:
                    return 0.2f;
                case 5:
                    return 0.3f;
                case 6:
                    return 0.4f;
                case 7:
                    return 0.5f;
                case 8:
                    return 0.6f;
                case 9:
                    return 0.7f;
                default:
                    if (levelDiff > 9)
                    {
                        return 0.8f;
                    }
                    break;
            }
            return v;
        }
    }
}
