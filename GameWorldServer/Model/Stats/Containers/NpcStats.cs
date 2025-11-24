using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs.Templates;
using GameWorldServer.Model.Stats.Enums;
using GameWorldServer.Network.Aion.Server;
using System.Diagnostics.CodeAnalysis;

namespace GameWorldServer.Model.Stats.Containers
{
    public class NpcStats : ACreatureStats
    {
        #region Variables
        protected NpcTemplate m_template;
        #endregion
        #region Properties
        public NpcObject NpcOwner => (NpcObject)m_owner;
        #endregion
        public NpcStats([NotNull] NpcObject owner) : base(owner)
        {
            m_template = owner.NpcTemplate;
        }

        public override CreatureStat Speed 
        { 
            get {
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

        public override CreatureStat MaxHealthPoint => GetStat(StatType.MaxHp, m_template.MaxHp);

        public override CreatureStat HitCount => GetStat(StatType.HitCount, m_template.HitCount);

        public override CreatureStat Concentration => GetStat(StatType.Concentration, m_template.Concentration);

        public override CreatureStat AttackDelay => GetStat(StatType.AttackDelay, m_template.AttackDelay);
        public override CreatureStat AttackRange => GetStat(StatType.AttackRange, (int)(m_template.PushedRange * 1500f));

        public override CreatureStat PhysicalDefend => GetStat(StatType.PhysicalDefend, m_template.PhysicalDefend);

        public override CreatureStat MagicalDefend => GetStat(StatType.MagicalDefend, m_template.MagicalDefend);

        public override CreatureStat MagicalResist => GetStat(StatType.MagicalResist, m_template.MagicalResist);

        public override CreatureStat MagicalSkillBoostResist => GetStat(StatType.MagicalSkillBoostResist, m_template.MagicalSkillBoostResist);

        public override CreatureStat PhysicalAttack => GetStat(StatType.PhyAttack, m_template.PhysicalAttack);

        public override CreatureStat MagicalAttack => GetStat(StatType.MagicalAttack, m_template.MagicalAttack);

        public override CreatureStat HealthRegeneration => GetStat(StatType.HpRegen, m_template.HpRegen);

        public override CreatureStat Dodge => GetStat(StatType.Dodge, m_template.Dodge);

        public override CreatureStat Parry => GetStat(StatType.Parry, m_template.Parry);

        public override CreatureStat Block => GetStat(StatType.Block, m_template.Block);

        public override CreatureStat PhysicalAccuracy => GetStat(StatType.HitAccuracy, m_template.HitAccuracy);

        public override CreatureStat PhysicalCritical => GetStat(StatType.Critical, m_template.Critical);

        public override CreatureStat MagicalAccuracy => GetStat(StatType.MagicalHitAccuracy, m_template.MagicalHitAccuracy);

        public override CreatureStat MagicalCritical => GetStat(StatType.MagicalCritical, m_template.MagicalCritical);

        public override CreatureStat MagicalSkillBoost => GetStat(StatType.MagicalSkillBoost, m_template.MagicalSkillBoost);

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
    }
}
