using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.AionObject.Items;
using GameWorldServer.Model.AionObject.Items.ItemStones;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs.Templates;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Summons;
using GameWorldServer.Model.Stats.Enums;
using GameWorldServer.Model.Stats.Functions;
using GameWorldServer.Network.Aion.Server;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace GameWorldServer.Model.Stats.Containers
{
    public class SummonStats : ACreatureStats
    {
        #region Variables
        protected NpcTemplate m_template;
        #endregion
        #region Properties
        public SummonObject SummonOwner => (SummonObject)m_owner;
        #endregion
        public SummonStats([NotNull] SummonObject owner) : base(owner)
        {
            m_template = owner.NpcTemplate;
        }

        public override CreatureStat Speed
        {
            get
            {
                int baseSpeed = (int)(m_template.MoveSpeedNormalRun * 1000f);
                if (m_owner.IsInCombatMode)
                {
                    baseSpeed = (int)(m_template.MoveSpeedCombatRun * 1000f);
                }
                if (m_owner.IsInState(CreatureState.Walking))
                {
                    baseSpeed = (int)(m_template.MoveSpeedNormalWalk * 1000f);
                }
                return GetStat(StatType.Speed, baseSpeed);
            }
        }
        public override CreatureStat MaxHealthPoint => GetStatWithMaster(StatType.MaxHp, m_template.MaxHp, m_template.MasterItemMaxHpRatio, m_template.MasterItemMaxHpLimit);

        public override CreatureStat HitCount => GetStatWithMaster(StatType.HitCount, m_template.HitCount);

        public override CreatureStat Concentration => GetStatWithMaster(StatType.Concentration, m_template.Concentration, m_template.MasterItemConcentrationRatio, m_template.MasterItemConcentrationLimit);

        public override CreatureStat AttackDelay => GetStatWithMaster(StatType.AttackDelay, m_template.AttackDelay);

        public override CreatureStat PhysicalDefend => GetStatWithMaster(StatType.PhysicalDefend, m_template.PhysicalDefend, m_template.MasterItemPhysicalDefendRatio, m_template.MasterItemPhysicalDefendLimit);

        public override CreatureStat MagicalDefend => GetStatWithMaster(StatType.MagicalDefend, m_template.MagicalDefend, m_template.MasterItemMagicalDefendRatio, m_template.MasterItemMagicalDefendLimit);

        public override CreatureStat MagicalResist => GetStatWithMaster(StatType.MagicalResist, m_template.MagicalResist, m_template.MasterItemMagicalResistRatio, m_template.MasterItemMagicalResistLimit);

        public override CreatureStat MagicalSkillBoostResist => GetStatWithMaster(StatType.MagicalSkillBoostResist, m_template.MagicalSkillBoostResist, m_template.MasterItemMagicalSkillBoostResistRatio, m_template.MasterItemMagicalSkillBoostResistLimit);

        public override CreatureStat PhysicalAttack => GetStatWithMaster(StatType.PhyAttack, m_template.PhysicalAttack, m_template.MasterItemPhysicalAttackRatio, m_template.MasterItemPhysicalAttackLimit);

        public override CreatureStat MagicalAttack => GetStatWithMaster(StatType.MagicalAttack, m_template.MagicalAttack, m_template.MasterItemMagicalAttackRatio, m_template.MasterItemMagicalAttackLimit);

        public override CreatureStat HealthRegeneration => GetStatWithMaster(StatType.HpRegen, m_template.HpRegen, m_template.MasterItemHpRegenRatio, m_template.MasterItemHpRegenLimit);

        public override CreatureStat Dodge => GetStatWithMaster(StatType.Dodge, m_template.Dodge, m_template.MasterItemDodgeRatio, m_template.MasterItemDodgeLimit);

        public override CreatureStat Parry => GetStatWithMaster(StatType.Parry, m_template.Parry, m_template.MasterItemParryRatio, m_template.MasterItemParryLimit);

        public override CreatureStat Block => GetStatWithMaster(StatType.Block, m_template.Block, m_template.MasterItemBlockRatio, m_template.MasterItemBlockLimit);

        public override CreatureStat PhysicalAccuracy => GetStatWithMaster(StatType.HitAccuracy, m_template.HitAccuracy, m_template.MasterItemHitAccuracyRatio, m_template.MasterItemHitAccuracyLimit);

        public override CreatureStat PhysicalCritical => GetStatWithMaster(StatType.Critical, m_template.Critical, m_template.MasterItemCriticalRatio, m_template.MasterItemCriticalLimit);

        public override CreatureStat MagicalAccuracy => GetStatWithMaster(StatType.MagicalHitAccuracy, m_template.MagicalHitAccuracy, m_template.MasterItemMagicalHitAccuracyRatio, m_template.MasterItemMagicalHitAccuracyLimit);

        public override CreatureStat MagicalCritical => GetStatWithMaster(StatType.MagicalCritical, m_template.MagicalCritical, m_template.MasterItemMagicalCriticalRatio, m_template.MasterItemMagicalCriticalLimit);

        public override CreatureStat MagicalSkillBoost => GetStatWithMaster(StatType.MagicalSkillBoost, m_template.MagicalSkillBoost, m_template.MasterItemMagicalSkillBoostRatio, m_template.MasterItemMagicalSkillBoostLimit);
        public override void OnIncreaseHealthPoint(StatAction action, int value, int skillId, EffectType actionLog)
        {
            m_owner.SendPacketNearbyObjects(new SP_AttackStatus(m_owner, m_owner, value, action, skillId, actionLog));
        }

        public override void OnIncreaseManaPoint(StatAction action, int value, int skillId, EffectType actionLog)
        {

        }

        public override void OnReduceHealthPoint()
        {

        }

        public override void OnReduceManaPoint()
        {

        }
        public CreatureStat GetStatWithMaster(StatType stat, int @base = 0, int bonusRate = 100, int limit = int.MaxValue)
        {
            var master = SummonOwner.Master.PlayerStats.GetItemStat(stat, @base, bonusRate);
            if (master.Value <= limit || limit == 0)
            {
                return master + GetStat(stat, @base);
            }
            var summon = GetStat(stat, @base);
            summon.Bonus += limit;
            return summon;
        }
    }
}
