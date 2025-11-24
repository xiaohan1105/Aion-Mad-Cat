using Common.Tasks;
using Common.Utilities;
using GameWorldServer.Data;
using GameWorldServer.Data.Templates.Models;
using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.AionObject.Items;
using GameWorldServer.Model.AionObject.Items.ItemStones;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Enums;
using GameWorldServer.Model.Stats.Enums;
using GameWorldServer.Model.Stats.Functions;
using GameWorldServer.Model.World.Services;
using GameWorldServer.Network.Aion.Server;
using System;
using System.Collections.Generic;

namespace GameWorldServer.Model.Stats.Containers
{
    public class PlayerStats : ACreatureStats
    {
        #region Variables
        protected static long sm_growthEnergyMax = 160000000L;
        protected static long sm_silverEnergyMax = 1000000L;
        protected static long sm_goldenEnergyMax = 625000000L;

        protected readonly object m_fplock = new object();
        protected readonly object m_dplock = new object();
        protected int? m_cachedFlyPoint;
        protected int? m_costFlyPoint;
        protected int m_flyPoint;
        protected volatile SimpleTask m_flyRestoreTask;
        protected volatile SimpleTask m_flyReductTask;
        protected int m_damagePoint;
        protected long m_reposteEnergy;
        protected long m_growthEnergy;
        protected long m_silverEnergy;
        protected long m_goldenEnergy;
        protected PlayerCharacterLevelStats m_playerStatsTemplate;
        #endregion
        #region Properties
        public int FlyPoint => m_flyPoint;
        public bool FlyIsFull => m_flyPoint == MaxFlyPoint.Value;
        public int DamagePoint => m_damagePoint;
        public long ReposteEnergy => m_reposteEnergy;
        public long GrowthEnergy => m_growthEnergy;
        public long SilverEnergy => m_silverEnergy;
        public long GoldenEnergy => m_goldenEnergy;
        #endregion
        public PlayerObject Player => (PlayerObject)m_owner;
        public PlayerStats(PlayerObject player) : base(player)
        {
            AddPlayerStatsTemplate(DataManager.Instance.PlayerCharacterStatSet.GetPlayerCharacterStat(player.PlayerTemplate.Class, player.Level));

            List<AStatFunction> statFunctions = new List<AStatFunction>();
            statFunctions.Add(new StatAddFunction(StatType.MaxFp, 60));
            statFunctions.Add(new StatAddFunction(StatType.MaxDp, 4000));
            statFunctions.Add(new StatAddFunction(StatType.FlyBoostSpeed, 10000));

            AddStat(Player, statFunctions);

            SynchronizeLifeWithMaxStats();
        }
        private void AddPlayerStatsTemplate(PlayerCharacterLevelStats playerCharacterStats)
        {
            if (playerCharacterStats == null) return;
            RemoveStat(m_playerStatsTemplate);

            List<AStatFunction> statFunctions = new List<AStatFunction>();
            statFunctions.Add(new StatAddFunction(StatType.Agi, playerCharacterStats.Agility));
            statFunctions.Add(new StatAddFunction(StatType.Kno, playerCharacterStats.Knowledge));
            statFunctions.Add(new StatAddFunction(StatType.Str, playerCharacterStats.Strength));
            statFunctions.Add(new StatAddFunction(StatType.Vit, playerCharacterStats.Vitality));
            statFunctions.Add(new StatAddFunction(StatType.Dex, playerCharacterStats.Dextelity));
            statFunctions.Add(new StatAddFunction(StatType.Wil, playerCharacterStats.Will));

            statFunctions.Add(new StatAddFunction(StatType.Block, playerCharacterStats.Block));
            statFunctions.Add(new StatAddFunction(StatType.Dodge, playerCharacterStats.Dodge));
            statFunctions.Add(new StatAddFunction(StatType.Parry, playerCharacterStats.Parry));

            statFunctions.Add(new StatAddFunction(StatType.MaxHp, playerCharacterStats.MaxHealthPoint));
            statFunctions.Add(new StatAddFunction(StatType.MaxMp, playerCharacterStats.MaxManaPoint));

            statFunctions.Add(new StatAddFunction(StatType.PhyAttack, playerCharacterStats.PhysicalAttack));
            statFunctions.Add(new StatAddFunction(StatType.HitAccuracy, playerCharacterStats.PhysicalAccuracy));
            statFunctions.Add(new StatAddFunction(StatType.Critical, playerCharacterStats.PhysicalCritical));

            statFunctions.Add(new StatAddFunction(StatType.MagicalHitAccuracy, playerCharacterStats.MagicalAccuracy));
            statFunctions.Add(new StatAddFunction(StatType.MagicalCritical, playerCharacterStats.MagicalCritical));

            statFunctions.Add(new StatAddFunction(StatType.PhysicalCriticalReduceRate, playerCharacterStats.PhysicalCriticalReduceRate));
            statFunctions.Add(new StatAddFunction(StatType.MagicalCriticalReduceRate, playerCharacterStats.MagicalCriticalReduceRate));

            m_playerStatsTemplate = playerCharacterStats;

            AddStat(m_playerStatsTemplate, statFunctions);
        }
        public void UpdatePlayerStatsTemplate()
        {
            if (m_playerStatsTemplate.Level != Player.Level)
            {
                AddPlayerStatsTemplate(DataManager.Instance.PlayerCharacterStatSet.GetPlayerCharacterStat(Player.PlayerTemplate.Class, Player.Level));
            }
        }

        #region Player Character Stats
        public override CreatureStat MainHandPhysicalAttack
        {
            get 
            {
                int baseValue = base.MainHandPhysicalAttack.Value;
                if (Player.Equipment.MainHandWeapon != null)
                {
                    var weapon = Player.Equipment.MainHandWeapon;
                    baseValue += weapon.Template.MeanDamage;
                    if (weapon.HasCompound)
                    {
                        baseValue += (weapon.CompoundTemplate.MeanDamage / 10);
                    }
                }
                return GetStat(StatType.PhyAttack, baseValue);
            }
        }
        public override CreatureStat MainHandMagicalAttack
        {
            get
            {
                int baseValue = base.MainHandMagicalAttack.Value;
                if (Player.Equipment.MainHandWeapon != null)
                {
                    var weapon = Player.Equipment.MainHandWeapon;
                    baseValue += weapon.Template.MeanDamage;
                    if (weapon.HasCompound)
                    {
                        baseValue += (weapon.CompoundTemplate.MeanDamage / 10);
                    }
                    return GetStat(StatType.MagicalAttack, baseValue);
                }
                return GetStat(StatType.MagicalAttack, baseValue);
            }
        }
        public CreatureStat SubHandPhysicalAttack
        {
            get
            {
                int baseValue = 0;
                var weapon = Player.Equipment.SubHandWeapon;
                if (weapon != null && !weapon.Template.IsShield && !weapon.Template.IsTwoHandWeapon)
                {
                    baseValue += weapon.Template.MeanDamage;
                    return GetStat(StatType.PhyAttack, (int)(baseValue * 0.98));
                }
                return GetStat(StatType.SubHandPhysicalAttack);
            }
        }
        public CreatureStat MainHandPhysicalCritical
        {
            get
            {
                return PhysicalCritical;
            }
        }
        public CreatureStat SubHandPhysicalCritical
        {
            get
            {
                var weapon = Player.Equipment.SubHandWeapon;
                if (weapon != null && !weapon.Template.IsShield && !weapon.Template.IsTwoHandWeapon)
                {
                    return GetStat(StatType.Critical, weapon.Template.Critical);
                }
                return GetStat(StatType.SubHandPhysicalCritical);
            }
        }
        public CreatureStat MainHandPhysicalAccuracy
        {
            get
            {
                int baseValue = PhysicalAccuracy.Value;
                if (Player.Equipment.MainHandWeapon != null)
                {
                    baseValue += Player.Equipment.MainHandWeapon.Template.HitAccuracy;
                }
                return GetStat(StatType.HitAccuracy, baseValue);
            }
        }
        public CreatureStat SubHandPhysicalAccuracy
        {
            get
            {
                var weapon = Player.Equipment.SubHandWeapon;
                if (weapon != null && !weapon.Template.IsShield && !weapon.Template.IsTwoHandWeapon)
                {
                    return GetStat(StatType.Critical, weapon.Template.Critical + PhysicalAccuracy.Value);
                }
                return GetStat(StatType.SubHandPhysicalCritical);
            }
        }
        public CreatureStat SubHandMagicalAttack
        {
            get
            {
                var weapon = Player.Equipment.SubHandWeapon;
                if (weapon != null && !weapon.Template.IsShield && !weapon.Template.IsTwoHandWeapon)
                {
                    return GetStat(StatType.MagicalAttack, (int)(weapon.Template.MeanDamage * 0.82));
                }
                return GetStat(StatType.SubHandPhysicalCritical);
            }
        }
        public override CreatureStat MaxHealthPoint => base.MaxHealthPoint;
        public override CreatureStat MaxManaPoint => base.MaxManaPoint;
        public override CreatureStat HealthRegeneration
        {
            get
            {
                int baseValue = m_owner.Level + 3;
                if (m_owner.IsInState(CreatureState.Resting))
                {
                    baseValue *= 8;
                }
                var stat = GetStat(StatType.HpRegen);
                stat.Base += baseValue;
                return stat;
            }
        }
        public override CreatureStat ManaRegeneration
        {
            get
            {
                int baseValue = m_owner.Level + 3;
                if (m_owner.IsInState(CreatureState.Resting))
                {
                    baseValue *= 8;
                }
                var stat = GetStat(StatType.MpRegen);
                stat.Base += baseValue;
                return stat;
            }
        }
        public CreatureStat MaxFlyPoint => GetStat(StatType.MaxFp);
        public CreatureStat MaxDamagePoint => GetStat(StatType.MaxDp);
        #region Attacks
        public override CreatureStat PhysicalAttack => GetStat(StatType.PhyAttack);
        #endregion
        #region Speeds
        public CreatureStat FlySpeed => GetStat(StatType.FlySpeed, (int)(Speed.Value * 1.5f));
        public CreatureStat FlyBoostSpeed => GetStat(StatType.FlyBoostSpeed);
        public override CreatureStat Speed
        {
            get
            {
                int baseSpeed = (int)(DataManager.Instance.PlayerMoveInfo.NormalMoveSpeed * 1000f);
                if (m_owner.IsInCombatMode)
                {
                    baseSpeed = (int)(DataManager.Instance.PlayerMoveInfo.CombatMoveSpeed * 1000f);
                }
                if (m_owner.IsInState(CreatureState.Walking))
                {
                    baseSpeed = (int)(baseSpeed * 0.25f);
                }
                return GetStat(StatType.Speed, baseSpeed);
            }
        }
        public override CreatureStat AttackDelay
        {
            get
            {
                int baseValue = 1500;
                var equipment = Player.Equipment;
                if (equipment.MainHandWeapon != null)
                {
                    baseValue = equipment.MainHandWeapon.Template.AttackDelay;
                    if (equipment.SubHandWeapon != null && equipment.SubHandWeapon != equipment.MainHandWeapon)
                    {
                        baseValue += equipment.SubHandWeapon.Template.AttackDelay / 3;
                    }
                }
                else if (equipment.SubHandWeapon != null)
                {
                    baseValue = equipment.SubHandWeapon.Template.AttackDelay;
                }
                return GetStat(StatType.AttackDelay, baseValue);
            }
        }
        #endregion
        #region Defends, Resists
        public CreatureStat WaterResist => GetStat(StatType.EdWater);
        public CreatureStat AirResist => GetStat(StatType.EdAir);
        public CreatureStat EarthResist => GetStat(StatType.EdEarth);
        public CreatureStat FireResist => GetStat(StatType.EdFire);
        public CreatureStat LightResist => GetStat(StatType.EdLight);
        public CreatureStat DarkResist => GetStat(StatType.EdDark);
        /// <summary>
        /// Strike Resist
        /// </summary>
        public CreatureStat PhysicalCriticalReduceRate => GetStat(StatType.PhysicalCriticalReduceRate, m_playerStatsTemplate.PhysicalCriticalReduceRate);
        /// <summary>
        /// Spell Resist
        /// </summary>
        public CreatureStat MagicalCriticalReduceRate => GetStat(StatType.MagicalCriticalReduceRate, m_playerStatsTemplate.MagicalCriticalReduceRate);
        /// <summary>
        /// Strike Fortitude
        /// </summary>
        public CreatureStat PhysicalCriticalDamageReduce => GetStat(StatType.PhysicalCriticalDamageReduce);
        /// <summary>
        /// Spell Fortitude
        /// </summary>
        public CreatureStat MagicalCriticalDamageReduce => GetStat(StatType.MagicalCriticalDamageReduce);
        #endregion
        #region General
        public override CreatureStat Concentration => GetStat(StatType.Concentration);
        public CreatureStat CancelLevel => GetStat(StatType.CancelLevel);
        public CreatureStat HighStrength => GetStat(StatType.HStr);
        public CreatureStat HighVitality => GetStat(StatType.HVit);
        public CreatureStat HighAgility => GetStat(StatType.HAgi);
        public CreatureStat HighDextelity => GetStat(StatType.HDex);
        public CreatureStat HighKnowledge => GetStat(StatType.HKno);
        public CreatureStat HighWill => GetStat(StatType.HWil);
        public CreatureStat MaxReposteEnergy => GetStat(StatType.MaxReposteEnergy);
        #endregion
        #endregion
        public bool UpdateStatInfo()
        {
            bool result = false;
            if (IsChanged(StatType.MaxHp))
            {
                CheckHealthPoint();
                result = true;
            }
            if (IsChanged(StatType.MaxMp))
            {
                CheckManaPoint();
                result = true;
            }
            if (IsChanged(StatType.MaxFp))
            {
                CheckFlyPoint();
                result = true;
            }
            if (IsChanged(StatType.Speed) || IsChanged(StatType.AttackDelay))
            {
                UpdateSpeedInfo();
                result = true;
            }
            if (m_hasChangedStat)
            {
                Player.PlayerController.OnUpdateStat();
                result = true;
            }
            SetAllUnChanged();
            return result;
        }
        public override void SynchronizeLifeWithMaxStats()
        {
            if (AlreadyDespawn) return;
            base.SynchronizeLifeWithMaxStats();
            SynchronizeFlyWithMaxStats();
        }
        public void SynchronizeFlyWithMaxStats()
        {
            int maxFp = MaxFlyPoint.Value;
            if (m_flyPoint != maxFp)
            {
                m_flyPoint = maxFp;
            }
        }
        void CheckFlyPoint()
        {
            int? oldFp = m_cachedFlyPoint;
            m_cachedFlyPoint = MaxFlyPoint.Value;
            if (oldFp != null && oldFp != m_cachedFlyPoint)
            {
                SetFlyPoint((int)Math.Round((double)(FlyPoint * (m_cachedFlyPoint / oldFp))));
            }
        }

        public int SetFlyPoint(int value)
        {
            lock (m_fplock)
            {
                int newFp = value;

                if (newFp < 0)
                {
                    newFp = 0;
                }

                m_flyPoint = newFp;
            }
            OnReduceFlyPoint();

            return m_flyPoint;
        }

        public int ReductFlyPoint(int value)
        {
            lock (m_fplock)
            {
                if (m_costFlyPoint != null)
                    value = m_costFlyPoint.Value;

                int newFp = m_flyPoint - value;

                if (newFp < 0)
                {
                    newFp = 0;
                }

                m_flyPoint = newFp;
            }
            OnReduceFlyPoint();

            return m_flyPoint;
        }

        public int SetDamagePoint(int value)
        {
            lock (m_dplock)
            {
                int newDp = value;

                if (newDp < 0)
                {
                    newDp = 0;
                }

                m_damagePoint = newDp;
            }
            OnUpdateDamagePoint();

            return m_damagePoint;
        }

        public int ReductDamagePoint(int value, bool percent = false)
        {
            lock (m_dplock)
            {
                if (percent)
                    value = (int)(MaxDamagePoint.Value * (value / 100f));

                int newDp = m_damagePoint - value;

                if (newDp < 0)
                {
                    newDp = 0;
                }

                m_damagePoint = newDp;
            }
            OnUpdateDamagePoint();

            return m_damagePoint;
        }

        public override void UpdateLifeStats()
        {
            base.UpdateLifeStats();

            int maxFp = MaxFlyPoint.Value;
            if (maxFp < m_flyPoint) m_flyPoint = maxFp;

            if (!Player.IsFlying && !Player.PlayerController.Sprinting) TriggerFlyPointRestore();
        }

        public void RestoreFlyPoint()
        {
            if (!Player.IsFlying && !Player.PlayerController.Sprinting)
                IncreaseFlyPoint(StatAction.NaturalFp, 1);
        }

        public void TriggerFlyPointRestore()
        {
            CancelFlyPointReduct();
            lock (m_fplock)
            {
                if (m_flyRestoreTask == null && !m_alreadyDespawn && !FlyIsFull)
                {
                    m_flyRestoreTask = ThreadPoolManager.Schedule($"flyrestore {m_owner.ObjectId}", () =>
                    {
                        if (m_alreadyDespawn || FlyIsFull) CancelFlyPointRestore();
                        else RestoreFlyPoint();
                    }, 2000, 1000);
                }
            }
        }

        public void CancelFlyPointRestore()
        {
            lock (m_fplock)
            {
                m_flyRestoreTask?.Deactivate();
                m_flyRestoreTask = null;
            }
        }
        public void TriggerFlyPointReduce(int? costFp = null)
        {
            CancelFlyPointRestore();
            if (!m_alreadyDespawn)
            {
                if (Player.IsAdmin) return;
                m_costFlyPoint = costFp;
                m_flyReductTask = ThreadPoolManager.Schedule($"flyreduct {m_owner.ObjectId}", () =>
                {
                    if (m_alreadyDespawn || !WorldService.Instance.IsInWorld(m_owner)) CancelRestoreTask();
                    else if (m_flyPoint == 0)
                    {
                        if (Player.FlyState > 0)
                        {
                            Player.PlayerMoveController.EndFly(true);
                        }
                        else
                        {
                            TriggerFlyPointRestore();
                        }
                    }
                    else
                    {
                        int cost = Player.FlyState == PlayerFlyState.Gliding ? 1 : 2;
                        if (costFp.HasValue)
                            cost = costFp.Value;

                        ReductFlyPoint(cost);
                        //TODO Special
                    }
                }, 2000, 2000);
            }
        }
        public void CancelFlyPointReduct()
        {
            lock (m_fplock)
            {
                m_flyReductTask?.Deactivate();
                m_flyReductTask = null;
            }
        }

        public int IncreaseFlyPoint(StatAction action, int value, int skillId = 0, EffectType actionLog = EffectType.Utility)
        {
            bool fpIncreased = false;

            lock (m_fplock)
            {
                if (AlreadyDespawn)
                {
                    return 0;
                }
                int newFp = m_flyPoint + value;
                if (newFp > MaxFlyPoint.Value)
                {
                    newFp = MaxFlyPoint.Value;
                }
                if (m_flyPoint != newFp)
                {
                    m_flyPoint = newFp;
                    fpIncreased = true;
                }
            }

            if (fpIncreased)
            {
                OnIncreaseFlyPoint(action, value, skillId, actionLog);
            }
            return m_flyPoint;
        }
        public int IncreaseDamagePoint(int value)
        {
            bool dpIncreased = false;

            lock (m_dplock)
            {
                if (AlreadyDespawn)
                {
                    return 0;
                }
                int newDp = m_damagePoint + value;
                if (newDp > MaxDamagePoint.Value)
                {
                    newDp = MaxDamagePoint.Value;
                }
                if (m_damagePoint != newDp)
                {
                    m_damagePoint = newDp;
                    dpIncreased = true;
                }
            }

            if (dpIncreased)
            {
                OnUpdateDamagePoint();
            }
            return m_damagePoint;
        }

        public override void OnIncreaseHealthPoint(StatAction action, int value, int skillId, EffectType actionLog)
        {
            if (value > 0)
            {
                Player.SendPacket(new SP_StatUpdateHealthPoint(HealthPoint, MaxHealthPoint.Value));
                Player.SendPacketNearbyObjects(new SP_AttackStatus(m_owner, m_owner, -value, action, skillId, actionLog), true);
            }
        }

        public override void OnIncreaseManaPoint(StatAction action, int value, int skillId, EffectType actionLog)
        {
            if (value > 0)
            {
                Player.SendPacket(new SP_StatUpdateManaPoint(ManaPoint, MaxManaPoint.Value));
                Player.SendPacketNearbyObjects(new SP_AttackStatus(m_owner, m_owner, -value, action, skillId, actionLog), true);
            }
        }

        public void OnIncreaseFlyPoint(StatAction action, int value, int skillId, EffectType actionLog)
        {
            if (value > 0)
            {
                Player.SendPacket(new SP_StatUpdateFlyPoint(FlyPoint, MaxFlyPoint.Value));
                Player.SendPacketNearbyObjects(new SP_AttackStatus(m_owner, m_owner, value, action, skillId, actionLog), true);
            }
        }

        public override void OnReduceHealthPoint()
        {
            Player.SendPacket(new SP_StatUpdateHealthPoint(HealthPoint, MaxHealthPoint.Value));
            TriggerLifeRestore();
        }

        public override void OnReduceManaPoint()
        {
            Player.SendPacket(new SP_StatUpdateManaPoint(ManaPoint, MaxManaPoint.Value));
            TriggerLifeRestore();
        }

        public void OnReduceFlyPoint()
        {
            Player.SendPacket(new SP_StatUpdateFlyPoint(FlyPoint, MaxFlyPoint.Value));
        }

        public void OnUpdateDamagePoint()
        {
            Player.SendPacketNearbyObjects(new SP_UpdateDamagePoint(Player.ObjectId, DamagePoint), true);
            Player.SendPacket(new SP_StatUpdateDamagePoint(DamagePoint));
        }

        public void AddInitStat(IStatOwner statOwner, IEnumerable<AStatFunction> statFunctions)
        {
            AddStat(statOwner, statFunctions);
            m_cachedHealthPoint = m_healthPoint = MaxHealthPoint.Value;
            m_cachedManaPoint = m_manaPoint = MaxManaPoint.Value;
            m_cachedFlyPoint = m_flyPoint = MaxFlyPoint.Value;
        }

        public CreatureStat GetItemStat(StatType stat, int @base = 0, int bonusRate = 100)
        {
            return GetStat(stat, @base, bonusRate, typeof(ItemObject), typeof(ItemManastone));//TODO Idian
        }
    }
}
