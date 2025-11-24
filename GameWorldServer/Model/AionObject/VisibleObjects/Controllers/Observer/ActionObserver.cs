using GameWorldServer.Factories;
using GameWorldServer.Model.AionObject.Effects;
using GameWorldServer.Model.AionObject.Items;
using GameWorldServer.Model.AionObject.VisibleObjects.Controllers.Observer.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Skills;
using GameWorldServer.Model.Skills.Enums;
using System;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Controllers.Observer
{
    public class ActionObserver
    {
        #region Variables
        private int m_calculateId;
        #endregion
        #region Properties
        public int CalculateId => m_calculateId;
        #endregion
        public readonly Action MoveAction;
        public readonly Action ReviveAction;
        public readonly Action DespawnAction;
        public readonly Action<ACreatureObject> AttackAction;
        public readonly Action<ACreatureObject> AttackedAction;
        public readonly Action<ACreatureObject> SpelledAction;
        public readonly Action<ACreatureObject> DamagedAction;
        public readonly Action<ACreatureObject> NormalAttackAction;
        public readonly Action<ACreatureObject> PhysicalAttackAction;
        public readonly Action<ACreatureObject> MagicalAttackAction;
        public readonly Action<ACreatureObject> SkillAttackAction;
        public readonly Action<ACreatureObject> NormalAttackedAction;
        public readonly Action<ACreatureObject> PhysicalAttackedAction;
        public readonly Action<ACreatureObject> MagicalAttackedAction;
        public readonly Action<ACreatureObject> SkillAttackedAction;
        public readonly Action<ACreatureObject> DotAttackedAction;
        public readonly Action<ACreatureObject> DeathAction;
        public readonly Action<ACreatureObject> HealAction;
        public readonly Action<ACreatureObject> HealedAction;
        public readonly Action<AbnormalState> AlteredStateSettedAction;
        public readonly Action<PlayerObject, ItemObject> EquipAction;
        public readonly Action<PlayerObject, ItemObject> UnEquipAction;
        public readonly Action<SkillObject> SkillUseAction;
        public readonly Action<SkillObject> SkillEndAction;
        public readonly Action<SkillEffect> StartEffectAction;
        public readonly Action<SkillEffect> EndEffectAction;
        public readonly Action<ItemObject> ItemUseAction;
        public readonly Action SummonReleaseAction;
        public readonly Action JoinedTeamAction;
        public readonly Action LeavedTeamAction;
        public readonly ObserverType Type;
        public static ActionObserver CreateMoveAction(Action action) => new ActionObserver(ObserverType.Move, action);
        public static ActionObserver CreateDespawnAction(Action action) => new ActionObserver(ObserverType.Despawn, action);
        public static ActionObserver CreateAttackAction(Action<ACreatureObject> action) => new ActionObserver(ObserverType.Attack, action);
        public static ActionObserver CreateAttackedAction(Action<ACreatureObject> action) => new ActionObserver(ObserverType.Attacked, action);
        public static ActionObserver CreateSpelledAction(Action<ACreatureObject> action) => new ActionObserver(ObserverType.Spelled, action);
        public static ActionObserver CreateDamagedAction(Action<ACreatureObject> action) => new ActionObserver(ObserverType.Damaged, action);
        public static ActionObserver CreateNormalAttackAction(Action<ACreatureObject> action) => new ActionObserver(ObserverType.NormalAttack, action);
        public static ActionObserver CreatePhysicalAttackAction(Action<ACreatureObject> action) => new ActionObserver(ObserverType.PhysicalAttack, action);
        public static ActionObserver CreateMagicalAttackAction(Action<ACreatureObject> action) => new ActionObserver(ObserverType.MagicalAttack, action);
        public static ActionObserver CreateSkillAttackAction(Action<ACreatureObject> action) => new ActionObserver(ObserverType.SkillAttack, action);
        public static ActionObserver CreateNormalAttackedAction(Action<ACreatureObject> action) => new ActionObserver(ObserverType.NormalAttacked, action);
        public static ActionObserver CreatePhysicalAttackedAction(Action<ACreatureObject> action) => new ActionObserver(ObserverType.PhysicalAttacked, action);
        public static ActionObserver CreateMagicalAttackedAction(Action<ACreatureObject> action) => new ActionObserver(ObserverType.MagicalAttacked, action);
        public static ActionObserver CreateSkillAttackedAction(Action<ACreatureObject> action) => new ActionObserver(ObserverType.SkillAttacked, action);
        public static ActionObserver CreateDotAttackedAction(Action<ACreatureObject> action) => new ActionObserver(ObserverType.DotAttacked, action);
        public static ActionObserver CreateHealAction(Action<ACreatureObject> action) => new ActionObserver(ObserverType.Heal, action);
        public static ActionObserver CreateHealedAction(Action<ACreatureObject> action) => new ActionObserver(ObserverType.Healed, action);
        public static ActionObserver CreateDeathAction(Action<ACreatureObject> action) => new ActionObserver(ObserverType.Death, action);
        public static ActionObserver CreateReviveAction(Action action) => new ActionObserver(ObserverType.Revive, action);
        public static ActionObserver CreateAbnormalStatusSettedAction(Action<AbnormalState> action) => new ActionObserver(ObserverType.AbnormalStateSetted, action);
        public static ActionObserver CreateEquipAction(Action<PlayerObject, ItemObject> action) => new ActionObserver(ObserverType.Equip, action);
        public static ActionObserver CreateUnEquipAction(Action<PlayerObject, ItemObject> action) => new ActionObserver(ObserverType.UnEquip, action);
        public static ActionObserver CreateSkillUseAction(Action<SkillObject> action) => new ActionObserver(ObserverType.SkillUse, action);
        public static ActionObserver CreateSkillEndAction(Action<SkillObject> action) => new ActionObserver(ObserverType.SkillEnd, action);
        public static ActionObserver CreateStartEffectAction(Action<SkillEffect> action) => new ActionObserver(ObserverType.StartEffect, action);
        public static ActionObserver CreateEndEffectAction(Action<SkillEffect> action) => new ActionObserver(ObserverType.EndEffect, action);
        public static ActionObserver CreateItemUseAction(Action<ItemObject> action) => new ActionObserver(ObserverType.ItemUse, action);
        public static ActionObserver CreateSummonReleaseAction(Action action) => new ActionObserver(ObserverType.SummonRelease, action);
        public static ActionObserver CreateJoinedTeamAction(Action action) => new ActionObserver(ObserverType.JoinedTeam, action);
        public static ActionObserver CreateLeavedTeamAction(Action action) => new ActionObserver(ObserverType.LeavedTeam, action);
        public ActionObserver(ObserverType type, Action action) : this()
        {
            Type = type;
            switch (type)
            {
                case ObserverType.Move:
                    MoveAction = action;
                    break;
                case ObserverType.Despawn:
                    DespawnAction = action;
                    break;
                case ObserverType.Revive:
                    ReviveAction = action;
                    break;
                case ObserverType.SummonRelease:
                    SummonReleaseAction = action;
                    break;
                case ObserverType.JoinedTeam:
                    JoinedTeamAction = action;
                    break;
                case ObserverType.LeavedTeam:
                    LeavedTeamAction = action;
                    break;
                default:
                    break;
            }
        }
        public ActionObserver(ObserverType type, Action<ACreatureObject> action) : this()
        {
            Type = type;
            switch (type)
            {
                case ObserverType.Attack:
                    AttackAction = action;
                    break;
                case ObserverType.Attacked:
                    AttackedAction = action;
                    break;
                case ObserverType.Spelled:
                    SpelledAction = action;
                    break;
                case ObserverType.Damaged:
                    DamagedAction = action;
                    break;
                case ObserverType.NormalAttack:
                    NormalAttackAction = action;
                    break;
                case ObserverType.PhysicalAttack:
                    PhysicalAttackAction = action;
                    break;
                case ObserverType.MagicalAttack:
                    MagicalAttackAction = action;
                    break;
                case ObserverType.SkillAttack:
                    SkillAttackAction = action;
                    break;
                case ObserverType.NormalAttacked:
                    NormalAttackedAction = action;
                    break;
                case ObserverType.PhysicalAttacked:
                    PhysicalAttackedAction = action;
                    break;
                case ObserverType.MagicalAttacked:
                    MagicalAttackedAction = action;
                    break;
                case ObserverType.SkillAttacked:
                    SkillAttackedAction = action;
                    break;
                case ObserverType.Heal:
                    HealAction = action;
                    break;
                case ObserverType.Healed:
                    HealedAction = action;
                    break;
                default:
                    break;
            }
        }
        public ActionObserver(ObserverType type, Action<AbnormalState> action) : this()
        {
            Type = type;
            switch (type)
            {
                case ObserverType.AbnormalStateSetted:
                    AlteredStateSettedAction = action;
                    break;
                default:
                    break;
            }
        }
        public ActionObserver(ObserverType type, Action<PlayerObject, ItemObject> action) : this()
        {
            Type = type;
            switch (type)
            {
                case ObserverType.Equip:
                    EquipAction = action;
                    break;
                case ObserverType.UnEquip:
                    UnEquipAction = action;
                    break;
                default:
                    break;
            }
        }
        public ActionObserver(ObserverType type, Action<SkillObject> action) : this()
        {
            Type = type;
            switch (type)
            {
                case ObserverType.SkillUse:
                    SkillUseAction = action;
                    break;
                case ObserverType.SkillEnd:
                    SkillEndAction = action;
                    break;
                default:
                    break;
            }
        }
        public ActionObserver(ObserverType type, Action<SkillEffect> action) : this()
        {
            Type = type;
            switch (type)
            {
                case ObserverType.StartEffect:
                    StartEffectAction = action;
                    break;
                case ObserverType.EndEffect:
                    EndEffectAction = action;
                    break;
                default:
                    break;
            }
        }
        public ActionObserver(ObserverType type, Action<ItemObject> action) : this()
        {
            Type = type;
            switch (type)
            {
                case ObserverType.ItemUse:
                    ItemUseAction = action;
                    break;
                default:
                    break;
            }
        }
        protected ActionObserver()
        {
            m_calculateId = GameIdFactory.Instance.NextId(GameIdStorageType.Observers);
        }
    }
}
