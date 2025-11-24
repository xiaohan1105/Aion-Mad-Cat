using AiCore.Enums;
using GameWorldServer.Helpers;
using GameWorldServer.Model.Ai;
using GameWorldServer.Model.AionObject.VisibleObjects.Controllers;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Ai;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Ai.Services;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Attack;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Effects;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Move;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Transform;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs.Summons;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Skills;
using GameWorldServer.Model.Skills.Services;
using GameWorldServer.Model.Stats.Enums;
using GameWorldServer.Network.Aion.Server;
using MathCore;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers
{
    public abstract class ACreatureController : AVisibleObjectController
    {
        #region Variables
        protected CreatureEffectController m_effectController;
        protected ACreatureAttackController m_attackController;
        protected CreatureTransformController m_transformController;
        protected ACreatureAi m_creatureAi;
        protected DateTime m_spawnedTime;
        protected ICasteable m_castingObject;
        protected ConcurrentDictionary<uint, SummonedObject<ACreatureObject>> m_summons;
        #endregion
        #region Properties
        public ACreatureObject CreatureOwner => (ACreatureObject)m_owner;
        public ACreatureMoveController CreatureMoveController => m_moveController as ACreatureMoveController;
        public CreatureEffectController EffectController => m_effectController;
        public ACreatureAttackController AttackController => m_attackController;
        public CreatureTransformController TransformController => m_transformController;
        public ACreatureAi CreatureAi => m_creatureAi;
        public DateTime SpawnedTime => m_spawnedTime;
        public ICasteable CastingObject { get => m_castingObject; set => m_castingObject = value; }
        public IEnumerable<SummonedObject<ACreatureObject>> Summons => m_summons.Values;
        public TrapObject FirstTrap => m_summons.Values.MinBy(s => s.CreatureController.SpawnedTime.Ticks) as TrapObject;
        public byte TrapCount => (byte)m_summons.Count(s => s.Value is TrapObject);
        #endregion
        protected ACreatureController(VisibleNearbyList nearbyList, ACreatureMoveController moveController, CreatureEffectController effectController, ACreatureAttackController attackController, CreatureTransformController transformController, ACreatureAi creatureAi) : base(nearbyList, moveController)
        {
            m_effectController = effectController;
            m_attackController = attackController;
            m_transformController = transformController;
            m_creatureAi = creatureAi;
            m_summons = new ConcurrentDictionary<uint, SummonedObject<ACreatureObject>>();
        }

        internal override void SetOwner([NotNull] VisibleObject creature)
        {
            base.SetOwner(creature);
            m_effectController.SetOwner(creature as ACreatureObject);
            m_attackController.SetOwner(creature as ACreatureObject);
            m_transformController.SetOwner(creature as ACreatureObject);
            m_creatureAi.SetOwner(creature as ACreatureObject);
        }
        #region Events
        public override void OnLostSeeObject(VisibleObject lostedSeeingObject)
        {
            if (CreatureOwner.Target == lostedSeeingObject)
            {
                CreatureOwner.Controller.ChangeTarget(null);
            }
        }
        public override void OnBeforeSpawn()
        {
            m_spawnedTime = DateTime.Now;
            CreatureOwner.CreatureStats.SynchronizeLifeWithMaxStats();
        }
        public virtual void OnDespawnSummonedObject(SummonedObject<ACreatureObject> summon)
        {
            m_summons.TryRemove(summon.ObjectId, out _);
        }
        public virtual void OnSpawnSummonedObject(SummonedObject<ACreatureObject> summon)
        {
            m_summons.TryAdd(summon.ObjectId, summon);
        }
        public virtual void OnDialogRequest(PlayerObject player)
        {
            m_owner.Controller.ChangeTarget(player);
            m_creatureAi.SetState(CreatureAiState.Talk);
            m_creatureAi.OnUserEvent(CreatureAiUserEvent.TalkedByUser, AiEnv.OnTalkedByUserEvent(m_creatureAi.Owner, player));
        }
        public virtual void OnHyperlinkClick(PlayerObject player, short hyperLinkId, int questId)
        {

        }
        public virtual void OnDialogClose(PlayerObject player)
        {
            m_creatureAi.UnSetState(CreatureAiState.Talk);
            if (m_owner.Target == player)
                m_owner.Controller.ChangeTarget(null);
            m_creatureAi.OnUserEvent(CreatureAiUserEvent.LeaveTalkedByUser, AiEnv.OnLeaveTalkedByUserEvent(m_creatureAi.Owner, player));
        }
        public virtual void OnCasting(ICasteable casteable)
        {
            m_castingObject = casteable;

            if (casteable is SkillObject)
            {
                m_creatureAi.SetState(CreatureAiState.UseSkill);
                var skill = (SkillObject)casteable;
                m_owner.SendPacketNearbyObjects(new SP_SkillCast(skill), true);
                if (skill.FirstTargetObject != skill.Effector)
                    m_owner.SendPacketNearbyObjects(new SP_AttackStatus(skill.Effector, skill.FirstTargetObject, 0, StatAction.Attack), true);
                AiNotifyService.OnSpell(m_creatureAi, skill);
            }
        }
        public virtual void OnCancelCasting(ICasteable casteable)
        {
            m_castingObject = null;

            if (casteable is SkillObject)
            {
                m_creatureAi.UnSetState(CreatureAiState.UseSkill);
                var skill = (SkillObject)casteable;
                if (m_owner is PlayerObject)
                    ((PlayerObject)m_owner).SkillList.RemoveDelay(skill.Template.DelayId);
                m_owner.SendPacketNearbyObjects(new SP_SkillCancel(CreatureOwner, skill.Template.Id), true);
            }

        }
        public virtual void OnEndCasting(ICasteable casteable)
        {
            m_castingObject = null;

            if (casteable is SkillObject)
            {
                m_creatureAi.OnGeneralEvent(CreatureAiGeneralEvent.Casted, AiEnv.Default(m_creatureAi.Owner));//TODO
                m_creatureAi.UnSetState(CreatureAiState.UseSkill);
                var skill = (SkillObject)casteable;
                m_owner.SendPacketNearbyObjects(new SP_SkillEndCast(skill), true);
                m_owner.SendPacketNearbyObjects(new SP_AttackStatus(skill.FirstTargetObject, skill.Effector, 0), true);

                AiNotifyService.OnSpelled(m_creatureAi, skill);
            }
        }
        public virtual void OnDie(ACreatureObject killer)
        {
            CreatureMoveController.StopMove();

            CancelCast();

            CreatureOwner.EffectController.RemoveAllEffect();

            CreatureOwner.SetState(CreatureState.Dead);

            m_owner.ObserverController.NotifyDeathObservers(killer);

            AiNotifyService.OnDie(m_creatureAi, killer);
        }

        public override void OnAfterSpawn()
        {
            m_creatureAi.OnGeneralEvent(CreatureAiGeneralEvent.Spawn, AiEnv.Default(m_creatureAi.Owner));
            if (m_owner.WorldPosition.LevelRegion.IsActive)
                AiWakeUpService.OnEnterWakeUp(m_creatureAi);
        }
        public override void OnDespawn()
        {
            base.OnDespawn();
            m_creatureAi.OnGeneralEvent(CreatureAiGeneralEvent.Despawn, AiEnv.Default(m_creatureAi.Owner));
        }
        public virtual void OnChangeType()
        {
            m_owner.SendPacketNearbyObjects(new SP_CostumSettings(CreatureOwner));
        }
        public virtual void OnChangeSeeState()
        {
            m_owner.SendPacketNearbyObjects(new SP_UpdateVisualState(CreatureOwner), true);
        }
        #endregion
        #region Actions
        public virtual void SayAll(string message, ChatType chatType = ChatType.Normal, short range = 50)
        {
            m_owner.NearbyList.DoOnAllPlayers(p => { if (GameMathHelper.IsInRange(m_owner, p, range)) p.PlayerController.OnMessage(new CreatureMessage(CreatureOwner, message, chatType)); });
        }
        public virtual bool UseSkill(uint targetObjectId, string skillName, ushort skillLevel, byte targetType = 0, Vector3F targetLocation = default, short hitTime = 1)
        {
            SkillObject skill = SkillService.GetSkill(CreatureOwner, skillName, targetObjectId, skillLevel, targetType, hitTime, targetLocation);
            return skill?.UseSkill() ?? false;
        }

        public virtual bool UseSkill(uint targetObjectId, ushort skillId, ushort skillLevel, byte targetType = 0, Vector3F targetLocation = default, short hitTime = 1)
        {
            SkillObject skill = SkillService.GetSkill(CreatureOwner, skillId, targetObjectId, skillLevel, targetType, hitTime, targetLocation);
            return skill?.UseSkill() ?? false;
        }
        public virtual bool UseChargeSkill(SkillObject skill, string chargeSkillName)
        {
            if (skill.FirstTargetObject?.CreatureStats.AlreadyDespawn ?? false || skill.TargetObjects.Count == 0) return false;
            SkillObject chargeSkill = SkillService.GetSkill(skill.Effector, chargeSkillName, skill.FirstTargetObject.ObjectId, skill.SkillLevel, skill.TargetType, skill.HitTime, skill.TargetLocation, skill.TargetObjects);
            return chargeSkill?.EndSkillCast() ?? false;
        }

        public virtual void CancelCast()
        {
            m_castingObject?.CancelCast();
            m_castingObject = null;
        }     
        public virtual void FleeFrom(ACreatureObject creature)
        {
            ChangeTarget(null);
            m_attackController.StopHating(creature);
        }
        #endregion
    }
}
