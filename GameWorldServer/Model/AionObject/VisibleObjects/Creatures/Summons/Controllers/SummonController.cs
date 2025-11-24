using Common.Utilities;
using GameWorldServer.Model.Ai.Npc;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Effects;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Transform;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Summons.Controllers.Attack;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Summons.Controllers.Move;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Summons.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Enums;
using GameWorldServer.Network.Aion.Server;
using System;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Summons.Controllers
{
    public class SummonController : ACreatureController
    {
        #region Variables
        protected UnsummonType m_unsummonType;
        #endregion
        #region Properties
        public SummonObject Summon => (SummonObject)m_owner;
        public UnsummonType UnsummonType => m_unsummonType;
        public SummonAttackController SummonAttackController => (SummonAttackController)m_attackController;
        public SummonMoveController SummonMoveController => (SummonMoveController)m_moveController;
        #endregion
        public SummonController() : base(new CreatureAwareNearbyList(), new SummonMoveController(), new CreatureEffectController(), new SummonAttackController(), new CreatureTransformController(), new BlankNpcAi())
        {
        }
        #region Events
        public override void OnSeeObject(VisibleObject seeingObject)
        {

        }

        public override void OnLostSeeObject(VisibleObject lostedSeeingObject)
        {
            base.OnLostSeeObject(lostedSeeingObject);
        }

        public override void OnChangeTarget()
        {

        }

        public override void OnBeforeSpawn()
        {
            base.OnBeforeSpawn();

            Summon.Master.PlayerController.OnSpawnSummon(Summon);
            m_owner.SendPacketNearbyObjects(new SP_Emotion(CreatureOwner, EmotionType.Emote_Start2));
            OnUpdate();
        }

        public override void OnRespawn()
        {

        }

        public override void OnDespawn()
        {
            Summon.Master.PlayerController.OnDespawnSummon();
            base.OnDespawn();
        }
        public void OnChangeMode(SummonMode mode, UnsummonType unsummonType)
        {
            m_unsummonType = unsummonType;
            switch (mode)
            {
                case SummonMode.Attack:
                    Summon.Master.SendPacket(SP_SystemMessage.STR_SKILL_SUMMON_ATTACK_MODE(m_owner.NameId));
                    Summon.Master.PlayerController.OnUpdateSummon();
                    break;
                case SummonMode.Guard:
                    CancelCast();
                    Summon.Master.SendPacket(SP_SystemMessage.STR_SKILL_SUMMON_GUARD_MODE(m_owner.NameId));
                    Summon.Master.PlayerController.OnUpdateSummon();
                    break;
                case SummonMode.Rest:
                    CancelCast();
                    Summon.Master.SendPacket(SP_SystemMessage.STR_SKILL_SUMMON_REST_MODE(m_owner.NameId));
                    Summon.Master.PlayerController.OnUpdateSummon();
                    break;
                case SummonMode.Release:
                    Summon.CreatureController.CancelCast();

                    switch (m_unsummonType)
                    {
                        case UnsummonType.Distance:
                            Summon.Master?.SendPacket(SP_SystemMessage.STR_SKILL_SUMMON_UNSUMMON_BY_TOO_DISTANCE);
                            break;
                        case UnsummonType.Command:
                            Summon.Master?.SendPacket(SP_SystemMessage.STR_SKILL_SUMMON_UNSUMMON_FOLLOWER(m_owner.NameId));
                            break;
                        default:
                            break;
                    }
                    if (m_unsummonType != UnsummonType.Logout)
                    {
                        Summon.Master?.PlayerController.OnUpdateSummon();
                    }
                    Summon.ObserverController.NotifySummonReleaseObservers();
                    AddTask(TaskId.Despawn, ThreadPoolManager.Schedule($"Summon despawn {m_owner.ObjectId} {Summon.Master?.Name ?? "Null master"}", () => m_owner.Controller.Delete(), 3000));
                    break;
                case SummonMode.Unk:
                    Summon.Master.PlayerController.OnUpdateSummon();
                    break;
                default:
                    break;
            }
        }
        public override void OnDie(ACreatureObject killer)
        {
            base.OnDie(killer);
            Summon.ChangeMode(SummonMode.Release, UnsummonType.Unspecifid);

            m_owner.SendPacketNearbyObjects(new SP_Emotion(Summon, EmotionType.Death, MotionType.None, killer == m_owner ? 0 : killer.ObjectId));

            //TODO hate
        }
        public void OnUpdate()
        {
            m_owner.SendPacketNearbyObjects(new SP_UpdateSummon(Summon));
        }
        #endregion
        #region Actions

        #endregion
    }
}
