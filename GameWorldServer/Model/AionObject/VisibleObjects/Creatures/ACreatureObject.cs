using GameWorldServer.Data;
using GameWorldServer.Data.Templates.Models;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Attack;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Effects;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Move;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Transform;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Templates;
using GameWorldServer.Model.Stats;
using GameWorldServer.Model.Stats.Containers;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures
{
    public abstract class ACreatureObject : VisibleObject, IStatOwner
    {
        #region Variables
        protected CreatureState m_state;
        protected CreatureType m_type;
        protected CreatureSeeState m_seeState;
        protected CreatureVisualState m_visualState;
        protected AttackType m_attackType;
        protected TribeRelation m_tribe;
        protected ACreatureStats m_creatureStats;
        #endregion
        #region Properties
        public CreatureState State => m_state;
        public CreatureType Type => m_type;
        public CreatureSeeState SeeState => m_seeState;
        public CreatureVisualState VisualState => m_visualState;
        public TribeRelation Tribe => m_tribe;
        public ACreatureStats CreatureStats => m_creatureStats;
        public ICreatureTemplate CreatureTemplate => (ICreatureTemplate)m_template;
        public ACreatureController CreatureController => (ACreatureController)m_controller;
        public ACreatureMoveController MoveController => CreatureController.CreatureMoveController;
        public ACreatureAttackController AttackController => CreatureController.AttackController;
        public CreatureEffectController EffectController => CreatureController.EffectController;
        public CreatureTransformController TransformController => CreatureController.TransformController;
        public ACreatureObject CreatureTarget => Target is ACreatureObject ? (ACreatureObject)Target : null;
        public virtual byte Level => CreatureTemplate?.Level ?? 1;
        public virtual Race Race => CreatureTemplate?.Race ?? Race.None;
        public bool IsCasting => CreatureController.CastingObject != null;
        public virtual bool IsFlying => false;
        public bool IsInCombatMode => IsInState(CreatureState.Attack);
        public virtual AttackType AttackType => m_attackType;
        #endregion
        protected ACreatureObject(uint objectId, ICreatureTemplate template, ACreatureController controller) : base(objectId, template, controller)
        {
            m_type = CreatureType.Peace;
            m_state = CreatureState.Active;
            m_seeState = CreatureSeeState.Normal;
            m_visualState = CreatureVisualState.Visible;
            m_attackType = AttackType.Physical;

            m_tribe = DataManager.Instance.TribeRelations.Contains(template.TribeName) ? DataManager.Instance.TribeRelations[template.TribeName] : null;
        }
        #region States
        public void SetState(CreatureState state)
        {
            m_state |= state;
        }
        public void SetStateAll(CreatureState state)
        {
            m_state = state;
        }
        public void UnSetState(CreatureState state)
        {
            m_state &= ~state;
        }
        public bool IsInState(CreatureState state)
        {
            return (m_state & state) == state;
        }
        public void SetVisualState(CreatureVisualState state)
        {
            ChangeVisualState(m_visualState | state);
        }
        public void SetVisualStateAll(CreatureVisualState state)
        {
            ChangeVisualState(state);
        }
        public void UnSetVisualState(CreatureVisualState state)
        {
            ChangeVisualState(m_visualState & ~state);
        }
        public bool IsInVisualState(CreatureVisualState state)
        {
            return (m_visualState & state) == state;
        }
        public void SetSeeState(CreatureSeeState state)
        {
            ChangeSeeState(m_seeState | state);
        }
        public void SetSeeStateAll(CreatureSeeState state)
        {
            ChangeSeeState(state);
        }
        public void UnSetSeeState(CreatureSeeState state)
        {
            ChangeSeeState(m_seeState & ~state);
        }
        public bool IsInSeeState(CreatureSeeState state)
        {
            return m_seeState.HasFlag(state);
        }
        #endregion

        public virtual CreatureType TribeCharacterType(ACreatureObject creature)
        {
            CreatureType type = CreatureType.Friend;
            if (m_tribe?.IsNone(creature.m_tribe) ?? false)
            {
                return CreatureType.Peace;
            }
            else if (m_tribe?.IsAggressive(creature.m_tribe) ?? false)
            {
                return CreatureType.Aggressive;
            }
            else if (m_tribe?.IsHostile(creature.m_tribe) ?? false)
            {
                return CreatureType.Attackable;
            }
            else if (m_tribe?.IsFriendly(creature.m_tribe) ?? false)
            {
                return CreatureType.Friend;
            }
            else if (m_tribe?.IsSupport(creature.m_tribe) ?? false)
            {
                return CreatureType.Support;
            }
            return type;
        }
        public virtual bool IsEnemy(ACreatureObject target)
        {
            if (target == null) return false;
            switch (TribeCharacterType(target))
            {
                case CreatureType.Attackable:
                case CreatureType.Aggressive:
                case CreatureType.Invulnerable:
                    return true;
            }
            return false;
        }
        public virtual bool IsAggressive(ACreatureObject target)
        {
            if (target == null) return false;
            return m_tribe?.IsAggressive(target.m_tribe) ?? false;
        }
        public virtual bool IsFriend(ACreatureObject target)
        {
            if (target == null) return false;
            switch (TribeCharacterType(target))
            {
                case CreatureType.Peace:
                case CreatureType.Friend:
                case CreatureType.Support:
                    return true;
            }
            return false;
        }
        public virtual bool CanSee(ACreatureObject creature)
        {
            if (creature != null)
            {
                if (creature.WorldPosition.IsInstance && creature.IsInVisualState(CreatureVisualState.Hide1) || creature.WorldPosition.IsInstance && creature.IsInVisualState(CreatureVisualState.Hide2))
                    return true;

                return (int)creature.VisualState <= (int)m_seeState;
            }
            return false;
        }
        public void ChangeType(CreatureType type)
        {
            m_type = type;
            CreatureController.OnChangeType();
        }
        public void ChangeSeeState(CreatureSeeState state)
        {
            m_seeState = state;
            CreatureController.OnChangeSeeState();
        }
        public void ChangeVisualState(CreatureVisualState state)
        {
            m_visualState = state;
            CreatureController.OnChangeSeeState();
        }
        public bool IsPvpTarget(ACreatureObject creature) => this is PlayerObject && creature is PlayerObject;
        public bool IsPveTarget(ACreatureObject creature) => (this is PlayerObject && creature is NpcObject) || (this is NpcObject && creature is PlayerObject);
    }
}
