using Common.Tasks;
using Common.Utilities;
using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using GameWorldServer.Model.Skills.Enums;
using GameWorldServer.Model.Stats.Enums;
using GameWorldServer.Model.Stats.Functions;
using GameWorldServer.Model.World.Services;
using GameWorldServer.Network.Aion.Server;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace GameWorldServer.Model.Stats.Containers
{
    public abstract class ACreatureStats
    {
        #region Variables
        readonly object m_hplock = new object();
        readonly object m_mplock = new object();
        readonly object m_lifeRestorelock = new object();
        readonly ConcurrentDictionary<StatType, SortedStatSet> m_creatureStats;

        protected ACreatureObject m_owner;
        protected LifeStatTaskType m_lifeStatTypes;
        protected bool m_hasChangedStat = false, m_alreadyDespawn = false;
        protected int? m_cachedHealthPoint, m_cachedManaPoint;
        protected int m_healthPoint, m_manaPoint;
        protected volatile SimpleTask m_lifeRestoreTask;
        #endregion
        #region Properties
        public bool AlreadyDespawn => m_alreadyDespawn;
        public LifeStatTaskType LifeStatTaskType => m_lifeStatTypes;
        public int HealthPoint => m_healthPoint;
        public byte HealthPercent => (byte)(100f * m_healthPoint / MaxHealthPoint.Value);
        public bool HealthIsFull => HealthPoint == MaxHealthPoint.Value;
        public int ManaPoint => m_manaPoint;
        public byte ManaPercent => (byte)(100f * m_manaPoint / MaxManaPoint.Value);
        public bool ManaIsFull => ManaPoint == MaxManaPoint.Value;
        #endregion

        protected ACreatureStats(ACreatureObject owner)
        {
            m_owner = owner;
            m_creatureStats = new ConcurrentDictionary<StatType, SortedStatSet>();
        }
        #region Character stats
        #region Character Life Stats
        public virtual CreatureStat MaxHealthPoint => GetStat(StatType.MaxHp);
        public virtual CreatureStat MaxManaPoint => GetStat(StatType.MaxMp);
        public virtual void SetHealthPoint(int healthPoint, bool percent = false)
        {
            bool hpNotAtMaxValue = false;
            lock (m_hplock)
            {
                m_healthPoint = percent ? (int)(healthPoint / 100f * MaxHealthPoint.Value) : healthPoint;

                if (m_healthPoint > 0)
                {
                    m_alreadyDespawn = false;
                }

                if (m_healthPoint < MaxHealthPoint.Value)
                {
                    hpNotAtMaxValue = true;
                }
            }
            if (hpNotAtMaxValue)
            {
                OnReduceHealthPoint();
            }
        }
        public virtual void SetManaPoint(int manaPoint, bool percent = false)
        {
            bool mpNotAtMaxValue = false;
            lock (m_hplock)
            {
                if (manaPoint < 0)
                {
                    m_manaPoint = 0;
                }
                else
                {
                    m_manaPoint = percent ? (int)(manaPoint / 100f * MaxHealthPoint.Value) : manaPoint;
                }

                if (m_manaPoint < MaxManaPoint.Value)
                {
                    mpNotAtMaxValue = true;
                }
            }
            if (mpNotAtMaxValue)
            {
                OnReduceManaPoint();
            }
        }
        public int ReduceHealthPoint(int value, [AllowNull] ACreatureObject killer = null, bool percent = false)
        {
            bool isDied = false;
            lock (m_hplock)
            {
                if (!AlreadyDespawn)
                {
                    if (percent)
                        value = (int)(MaxHealthPoint.Value * (value / 100f));

                    int newHp = HealthPoint - value;

                    if (newHp < 0)
                    {
                        newHp = 0;
                        m_alreadyDespawn = true;
                        isDied = true;
                    }
                    m_healthPoint = newHp;
                }
            }
            if (value != 0)
            {
                OnReduceHealthPoint();
            }
            if (isDied)
            {
                m_owner.CreatureController.OnDie(killer);
            }
            return HealthPoint;
        }
        public int ReduceManaPoint(int value, bool percent = false)
        {
            lock (m_mplock)
            {
                if (percent)
                    value = (int)(MaxManaPoint.Value * (value / 100f));

                int newMp = ManaPoint - value;

                if (newMp < 0)
                {
                    newMp = 0;
                }
                m_manaPoint = newMp;
            }
            if (value != 0)
            {
                OnReduceManaPoint();
            }
            return HealthPoint;
        }
        public int IncreaseHealthPoint(StatAction action, int value, int skillId = 0, EffectType actionLog = EffectType.Utility)
        {
            bool hpIncreased = false;
            lock (m_hplock)
            {
                if (AlreadyDespawn)
                {
                    return 0;
                }
                int newHp = m_healthPoint + value;
                if (newHp > MaxHealthPoint.Value)
                {
                    newHp = MaxHealthPoint.Value;
                }
                if (m_healthPoint != newHp)
                {
                    m_healthPoint = newHp;
                    hpIncreased = true;
                }
            }

            if (hpIncreased)
            {
                OnIncreaseHealthPoint(action, value, skillId, actionLog);
            }
            return m_healthPoint;
        }
        public int IncreaseManaPoint(StatAction action, int value, int skillId = 0, EffectType actionLog = EffectType.Utility)
        {
            bool mpIncreased = false;

            lock (m_mplock)
            {
                if (AlreadyDespawn)
                {
                    return 0;
                }
                int newMp = m_manaPoint + value;
                if (newMp > MaxManaPoint.Value)
                {
                    newMp = MaxManaPoint.Value;
                }
                if (m_manaPoint != newMp)
                {
                    m_manaPoint = newMp;
                    mpIncreased = true;
                }
            }

            if (mpIncreased)
            {
                OnIncreaseManaPoint(action, value, skillId, actionLog);
            }
            return m_manaPoint;
        }
        public void RestoreHealthPoint()
        {
            if (!m_owner.State.HasFlag(CreatureState.Attack))
                IncreaseHealthPoint(StatAction.NaturalHp, HealthRegeneration.Value);
        }
        public void RestoreManaPoint()
        {
            IncreaseManaPoint(StatAction.NaturalMp, ManaRegeneration.Value);
        }
        public virtual void UpdateLifeStats()
        {
            int maxHp = MaxHealthPoint.Value;
            if (maxHp < m_healthPoint) m_healthPoint = maxHp;

            int maxMp = MaxManaPoint.Value;
            if (maxMp < m_manaPoint) m_manaPoint = maxMp;

            if (!HealthIsFull || !ManaIsFull)
            {
                TriggerLifeRestore();
            }
        }
        public virtual void SynchronizeLifeWithMaxStats()
        {
            SynchronizeHealthWithMaxStats();
            SynchronizeManahWithMaxStats();
        }
        public void SynchronizeHealthWithMaxStats()
        {
            int maxHp = MaxHealthPoint.Value;
            if (HealthPoint != maxHp)
            {
                m_healthPoint = maxHp;
            }
        }
        public void SynchronizeManahWithMaxStats()
        {
            int maxMp = MaxManaPoint.Value;
            if (ManaPoint != maxMp)
            {
                m_manaPoint = maxMp;
            }
        }
        public void TriggerLifeRestore()
        {
            lock (m_lifeRestorelock)
            {
                if (m_lifeRestoreTask == null && !m_alreadyDespawn)
                {
                    m_lifeRestoreTask = ThreadPoolManager.Schedule($"liferestore {m_owner.ObjectId}", () =>
                    {
                        if (m_alreadyDespawn || !WorldService.Instance.IsInWorld(m_owner)) CancelRestoreTask();
                        else
                        {
                            RestoreHealthPoint();
                            RestoreManaPoint();
                        }
                    }, 1700, 6000);
                }
            }
        }
        public void CancelRestoreTask()
        {
            m_lifeRestoreTask?.Deactivate();
        }
        protected void CheckHealthPoint()
        {
            int? oldHp = m_cachedHealthPoint;
            m_cachedHealthPoint = MaxHealthPoint.Value;
            if (oldHp != null && oldHp != m_cachedHealthPoint)
            {
                SetHealthPoint((int)MathF.Round((float)(HealthPoint * (1f * m_cachedHealthPoint / oldHp))));
            }
        }
        protected void CheckManaPoint()
        {
            int? oldMp = m_cachedManaPoint;
            m_cachedManaPoint = MaxManaPoint.Value;
            if (oldMp != null && oldMp != m_cachedManaPoint)
            {
                SetManaPoint((int)MathF.Round((float)(ManaPoint * (1f * m_cachedManaPoint / oldMp))));
            }
        }
        public abstract void OnIncreaseHealthPoint(StatAction action, int value, int skillId, EffectType actionLog);
        public abstract void OnIncreaseManaPoint(StatAction action, int value, int skillId, EffectType actionLog);
        public abstract void OnReduceHealthPoint();
        public abstract void OnReduceManaPoint();
        #endregion
        public virtual CreatureStat AttackRange => GetStat(StatType.AttackRange);
        public virtual CreatureStat HitCount => GetStat(StatType.HitCount);
        public virtual CreatureStat Concentration => GetStat(StatType.Concentration);
        #region Speeds
        public virtual CreatureStat Speed => GetStat(StatType.Speed);
        public virtual CreatureStat AttackDelay => GetStat(StatType.AttackDelay);
        public virtual CreatureStat BoostCastingTime => GetStat(StatType.BoostCastingTime, 100);
        public virtual CreatureStat CastingTime => GetStat(StatType.CastingSpeed, 1);
        public virtual float CastingSpeed
        {
            get
            {
                var delta = 1 - (BoostCastingTime.Value - 100f) / 100f;
                return (float)(CastingTime.Value * delta == 0 ? 1f : delta);
            }
        }
        public virtual float GetCastingSpeedWithSubType(SkillSubType subType)
        {
            float boost = BoostCastingTime.Value + (subType == SkillSubType.None ? 0 : GetStat(subType.GetCastingBoostStatType()).Value);
            var delta = 1 - (boost - 100f) / 100f;
            return (float)(CastingTime.Value * delta == 0 ? 1f : delta);
        }
        #endregion
        #region Defends, Resists
        public virtual CreatureStat PhysicalDefend => GetStat(StatType.PhysicalDefend);
        public virtual CreatureStat MagicalDefend => GetStat(StatType.MagicalDefend);
        public virtual CreatureStat MagicalResist => GetStat(StatType.MagicalResist);
        public virtual CreatureStat MagicalSkillBoostResist => GetStat(StatType.MagicalSkillBoostResist);
        #endregion
        #region Attacks
        public virtual CreatureStat PhysicalAttack => GetStat(StatType.PhyAttack);
        public virtual CreatureStat MagicalAttack => GetStat(StatType.MagicalAttack);
        public virtual CreatureStat MainHandPhysicalAttack => PhysicalAttack;
        public virtual CreatureStat MainHandMagicalAttack => MagicalAttack;
        #endregion
        #region Base Stats
        public virtual CreatureStat Strength => GetStat(StatType.Str);
        public virtual CreatureStat Vitality => GetStat(StatType.Vit);
        public virtual CreatureStat Agility => GetStat(StatType.Agi);
        public virtual CreatureStat Dextelity => GetStat(StatType.Dex);
        public virtual CreatureStat Knowledge => GetStat(StatType.Kno);
        public virtual CreatureStat Will => GetStat(StatType.Wil);
        #endregion
        #region General
        public virtual CreatureStat HealthRegeneration => GetStat(StatType.HpRegen);
        public virtual CreatureStat ManaRegeneration => GetStat(StatType.MpRegen);
        public virtual CreatureStat Dodge => GetStat(StatType.Dodge);
        public virtual CreatureStat Parry => GetStat(StatType.Parry);
        public virtual CreatureStat Block => GetStat(StatType.Block);
        public virtual CreatureStat PhysicalAccuracy => GetStat(StatType.HitAccuracy);
        public virtual CreatureStat PhysicalCritical => GetStat(StatType.Critical);
        public virtual CreatureStat MagicalAccuracy => GetStat(StatType.MagicalHitAccuracy);
        public virtual CreatureStat MagicalCritical => GetStat(StatType.MagicalCritical);
        #endregion
        #region Boosts
        public virtual CreatureStat HealSkillBoost => GetStat(StatType.HealSkillBoost);
        public virtual CreatureStat BoostHate => GetStat(StatType.BoostHate);
        public virtual CreatureStat MagicalSkillBoost => GetStat(StatType.MagicalSkillBoost);
        #endregion
        #endregion
        public CreatureStat GetStat(StatType stat, int @base = 0, int bonusRate = 100, params Type[] statOwnerTypes)
        {
            CreatureStat characterStat = new CreatureStat(m_owner, stat, @base, bonusRate);
            GetStat(stat, ref characterStat, statOwnerTypes);
            return characterStat;
        }
        public void GetStat(StatType statName, ref CreatureStat stat, params Type[] statOwnerTypes)
        {
            if (!m_creatureStats.ContainsKey(statName)) return;
            m_creatureStats[statName].ApplyFunction(ref stat, statOwnerTypes);
        }
        public void AddStatSingle(IStatOwner statOwner, params AStatFunction[] statFunctions)
        {
            AddStat(statOwner, statFunctions);
        }
        public void AddStat(IStatOwner statOwner, IEnumerable<AStatFunction> statFunctions)
        {
            StatFunctionProxy functionProxy;
            foreach (var function in statFunctions)
            {
                functionProxy = new StatFunctionProxy(statOwner, function);
                AddFunctionToStat(function.StatName, functionProxy);
                m_hasChangedStat = true;
            }
        }
        void AddFunctionToStat(StatType statType, StatFunctionProxy functionProxy)
        {
            SortedStatSet stats;

            if (!m_creatureStats.ContainsKey(statType))
            {
                m_creatureStats.TryAdd(statType, new SortedStatSet());
            }
            stats = m_creatureStats[statType];
            stats.Add(functionProxy);
            stats.IsChanged = true;

            if(statType.IsMultipart())
            {
                var childStats = statType.GetPartStats();
                foreach (var childStat in childStats)
                {
                    AddFunctionToStat(childStat, functionProxy);
                }
            }
        }
        public int RemoveStat(IStatOwner statOwner, StatType statName = StatType.None)
        {
            int removedCount = 0;
            int unitCount;
            if (statName != StatType.None)
            {
                if (m_creatureStats.ContainsKey(statName))
                {
                    removedCount = m_creatureStats[statName].Remove(statOwner);
                    if (removedCount > 0) m_creatureStats[statName].IsChanged = true;
                }
            }
            else
            {
                foreach (var stats in m_creatureStats)
                {
                    unitCount = stats.Value.Remove(statOwner);
                    if (unitCount > 0) stats.Value.IsChanged = true;
                    removedCount += unitCount;
                }
            }
            if (removedCount > 0) m_hasChangedStat = true;
            return removedCount;
        }
        public void UpdateSpeedInfo()
        {
            m_owner.SendPacketNearbyObjects(new SP_Emotion(m_owner, EmotionType.Emote_Start2), true);
        }
        public bool IsChanged(StatType stat)
        {
            if (!m_creatureStats.ContainsKey(stat))
            {
                return false;
            }
            return m_creatureStats[stat].IsChanged;
        }
        protected void SetChanged(StatType stat, bool value)
        {
            if (!m_creatureStats.ContainsKey(stat))
            {
                return;
            }
            m_creatureStats[stat].IsChanged = value;
        }
        protected void SetAllUnChanged()
        {
            foreach (var stats in m_creatureStats)
            {
                if (stats.Value.IsChanged)
                {
                    stats.Value.IsChanged = false;
                }
            }
            m_hasChangedStat = false;
        }
    }
    class SortedStatSet
    {
        #region Variables
        protected SortedList<FunctionType, List<StatFunctionProxy>> m_proxies;
        #endregion
        public bool IsChanged = false;

        public SortedStatSet()
        {
            m_proxies = new SortedList<FunctionType, List<StatFunctionProxy>>();
            var values = Enum.GetValues(typeof(FunctionType));
            foreach (var type in values)
            {
                m_proxies.Add((FunctionType)type, new List<StatFunctionProxy>());
            }
        }

        public void Add(StatFunctionProxy function)
        {
            m_proxies[function.StatFunction.Priority].Add(function);
        }
        public void ApplyFunction(ref CreatureStat stat, params Type[] statOwnerTypes)
        {
            foreach (var proxies in m_proxies.Values)
            {
                foreach (var statFunction in proxies)
                {
                    if ((statOwnerTypes?.Length ?? 1) != 0 && !statOwnerTypes.Contains(statFunction.StatOwner.GetType())) continue;
                    if (statFunction.Validate(stat))
                        statFunction.ApplyFunction(ref stat);
                }
            }
        }
        public int Remove(IStatOwner statOwner)
        {
            int result = 0;
            foreach (var proxies in m_proxies.Values)
            {
                result += proxies.RemoveAll(p => p.StatOwner == statOwner);
            }
            return result;
        }
    }

    class StatFunctionProxy
    {
        internal IStatOwner StatOwner;
        internal AStatFunction StatFunction;

        internal StatFunctionProxy(IStatOwner statOwner, AStatFunction statFunction)
        {
            StatOwner = statOwner;
            StatFunction = statFunction;
        }

        internal void ApplyFunction(ref CreatureStat stat)
        {
            StatFunction.ApplyFunction(ref stat);
        }
        internal bool Validate(CreatureStat stat)
        {
            return StatFunction.Validate(stat);
        }
    }
}
