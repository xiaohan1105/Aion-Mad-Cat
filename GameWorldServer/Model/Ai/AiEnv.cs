using AiCore.Templates.Enums;
using Common.Utilities;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Move.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Enums;
using GameWorldServer.Model.Dialogs.Templates;
using GameWorldServer.Model.Skills;
using GameWorldServer.Model.Skills.Enums;
using System.Linq;

namespace GameWorldServer.Model.Ai
{
    public class AiEnv
    {
        #region Variables
        protected ACreatureObject m_owner;
        protected BTimerIndicator m_bTimer;
        protected MovementMask m_movementMask;
        protected AbnormalState m_abnormalState;
        protected HyperLink m_hyperlink;
        protected ACreatureObject m_seen;
        protected ACreatureObject m_eventTarget;
        protected PlayerObject m_talker;
        protected ACreatureObject m_caster;
        protected ACreatureObject m_attacker;
        protected ACreatureObject m_friend;
        protected ACreatureObject m_killer;
        protected ACreatureObject m_partyMember;
        protected SkillObject m_skill;
        protected AiMessage m_aiMessage;
        #endregion
        #region Properties
        public ACreatureObject Owner => m_owner;
        public BTimerIndicator BattleTimer => m_bTimer;
        public MovementMask MovementMask => m_movementMask;
        public AbnormalState AbnormalState => m_abnormalState;
        public HyperLink HyperLink => m_hyperlink;
        public ACreatureObject Seen => m_seen;
        public ACreatureObject EventTarget => m_eventTarget;
        public PlayerObject Talker => m_talker;
        public ACreatureObject Caster => m_caster;
        public ACreatureObject Attacker => m_attacker;
        public ACreatureObject Friend => m_friend;
        public ACreatureObject Killer => m_killer;
        public ACreatureObject PartyMember => m_partyMember;
        public SkillObject Skill => m_skill;
        public AiMessage AiMessage => m_aiMessage;
        #endregion
        public AiEnv(ACreatureObject owner)
        {
            m_owner = owner;
        }
        public static AiEnv Default(ACreatureObject owner) => new AiEnv(owner);
        #region Events
        public static AiEnv OnDamage(ACreatureObject owner, ACreatureObject damager) => new AiEnv(owner)
        {
            m_attacker = damager,
            m_eventTarget = damager
        };
        public static AiEnv OnSeeUserEvent(ACreatureObject owner, PlayerObject player) => new AiEnv(owner)
        {
            m_seen = player,
            m_eventTarget = player
        };
        public static AiEnv OnSeeNpcEvent(ACreatureObject owner, ACreatureObject creature) => new AiEnv(owner)
        {
            m_seen = creature,
            m_eventTarget = creature
        };
        public static AiEnv OnSeeUserMoveEvent(ACreatureObject owner, PlayerObject player) => new AiEnv(owner)
        {
            m_seen = player,
            m_eventTarget = player
        };
        public static AiEnv OnSeeNpcMoveEvent(ACreatureObject owner, ACreatureObject creature) => new AiEnv(owner)
        {
            m_seen = creature,
            m_eventTarget = creature
        };
        public static AiEnv OnSeeFriendAttackingEvent(ACreatureObject owner, ACreatureObject friend) => new AiEnv(owner)
        {
            m_seen = friend,
            m_friend = friend,
            m_eventTarget = friend
        };
        public static AiEnv OnEnterAttackStateEvent(ACreatureObject owner, ACreatureObject damager) => new AiEnv(owner)
        {
            m_attacker = damager,
            m_eventTarget = damager
        };
        public static AiEnv OnAttackEvent(ACreatureObject owner, ACreatureObject attacker) => new AiEnv(owner)
        {
            m_seen = attacker,
            m_attacker = attacker,
            m_eventTarget = attacker
        };

        public static AiEnv OnSeeFriendKilledByUserEvent(ACreatureObject owner, ACreatureObject friend, PlayerObject killer) => new AiEnv(owner)
        {
            m_seen = friend,
            m_friend = friend,
            m_killer = killer,
            m_eventTarget = friend
        };
        public static AiEnv OnSeeSpellEvent(ACreatureObject owner, SkillObject skill) => new AiEnv(owner)
        {
            m_skill = skill,
            m_caster = skill.Effector,
            m_seen = skill.Effector,
            m_eventTarget = skill.Effector
        };
        public static AiEnv OnSeeAttackedEvent(ACreatureObject owner, ACreatureObject attacked, ACreatureObject attacker) => new AiEnv(owner)
        {
            m_seen = attacked,
            m_attacker = attacker,
            m_eventTarget = attacker
        };

        public static AiEnv OnIdleTimerEvent(ACreatureObject owner, MovementMask movementMask) => new AiEnv(owner)
        {
            m_movementMask = movementMask
        };

        public static AiEnv OnSeeMasterSpelledEvent(ACreatureObject owner, SkillObject skill) => new AiEnv(owner)
        {
            m_skill = skill,
            m_caster = skill.Effector,
            m_seen = skill.Effector,
            m_eventTarget = skill.Effector
        };
        public static AiEnv OnBattleTimerEvent(ACreatureObject owner, BTimerIndicator bTimerIndicator) => new AiEnv(owner)
        {
            m_bTimer = bTimerIndicator
        };
        public static AiEnv OnMessageEvent(ACreatureObject owner, AiMessage message) => new AiEnv(owner)
        {
            m_aiMessage = message,
            m_eventTarget = message.Sender
        };
        public static AiEnv OnAttackedEvent(ACreatureObject owner, ACreatureObject attacker) => new AiEnv(owner)
        {
            m_attacker = attacker,
            m_eventTarget = attacker
        };
        public static AiEnv OnSpelledEvent(ACreatureObject owner, SkillObject skill) => new AiEnv(owner)
        {
            m_skill = skill,
            m_caster = skill.Effector,
            m_attacker = skill.Effector,
            m_eventTarget = skill.Effector
        };
        public static AiEnv OnFriendSpellingEvent(ACreatureObject owner, SkillObject skill) => new AiEnv(owner)
        {
            m_skill = skill,
            m_caster = skill.Effector,
            m_friend = skill.Effector,
            m_attacker = skill.Effector,
            m_eventTarget = skill.Effector
        };
        public static AiEnv OnSeeFriendAttackedEvent(ACreatureObject owner, ACreatureObject friend, ACreatureObject attacker) => new AiEnv(owner)
        {
            m_friend = friend,
            m_attacker = attacker,
            m_eventTarget = attacker
        };
        public static AiEnv OnFriendSpelledEvent(ACreatureObject owner, SkillObject skill) => new AiEnv(owner)
        {
            m_skill = skill,
            m_caster = skill.Effector,
            m_friend = skill.Effector,
            m_eventTarget = skill.Effector
        };
        public static AiEnv OnKilledByUserEvent(ACreatureObject owner, PlayerObject killer) => new AiEnv(owner)
        {
            m_killer = killer,
            m_eventTarget = killer
        };
        public static AiEnv OnKilledByNpcEvent(ACreatureObject owner, ACreatureObject killer) => new AiEnv(owner)
        {
            m_killer = killer,
            m_eventTarget = killer
        };
        public static AiEnv OnSenseFriendKilledByUserEvent(ACreatureObject owner, ACreatureObject friend, PlayerObject killer) => new AiEnv(owner)
        {
            m_killer = killer,
            m_friend = friend,
            m_eventTarget = killer
        };
        public static AiEnv OnTalkedByUserEvent(ACreatureObject owner, PlayerObject talker) => new AiEnv(owner)
        {
            m_talker = talker,
            m_eventTarget = talker
        };
        public static AiEnv OnHealedByUserEvent(ACreatureObject owner, PlayerObject player) => new AiEnv(owner)
        {
            m_eventTarget = player
        };
        public static AiEnv OnFriendEnterAttackStateEvent(ACreatureObject owner, ACreatureObject friend, ACreatureObject attacker) => new AiEnv(owner)
        {
            m_attacker = attacker,
            m_friend = friend,
            m_eventTarget = friend
        };
        public static AiEnv OnHyperlinkClickedEvent(ACreatureObject owner, PlayerObject talker, HyperLink hyperLink) => new AiEnv(owner)
        {
            m_talker = talker,
            m_hyperlink = hyperLink,
            m_eventTarget = talker
        };
        public static AiEnv OnUserEnterSensoryAreaEvent(ACreatureObject owner, PlayerObject player) => new AiEnv(owner)
        {
            m_eventTarget = player
        };
        public static AiEnv OnUserLeaveSensoryAreaEvent(ACreatureObject owner, PlayerObject player) => new AiEnv(owner)
        {
            m_eventTarget = player
        };
        public static AiEnv OnPartyMbrAttackingEvent(ACreatureObject owner, ACreatureObject member) => new AiEnv(owner)
        {
            m_eventTarget = member,
            m_partyMember = member
        };

        public static AiEnv OnPartyMbrAttackedEvent(ACreatureObject owner, ACreatureObject member, ACreatureObject attacker) => new AiEnv(owner)
        {
            m_attacker = attacker,
            m_eventTarget = attacker,
            m_partyMember = member
        };
        public static AiEnv OnPartyMbrAttackedEvent(ACreatureObject owner, ACreatureObject member, SkillObject skill) => new AiEnv(owner)
        {
            m_skill = skill,
            m_caster = skill.Effector,
            m_attacker = skill.Effector,
            m_eventTarget = skill.Effector,
            m_partyMember = member
        };
        public static AiEnv OnPartyMbrEnterAttackStateEvent(ACreatureObject owner, ACreatureObject member, ACreatureObject attacker) => new AiEnv(owner)
        {
            m_attacker = attacker,
            m_eventTarget = member,
            m_partyMember = member
        };
        public static AiEnv OnMasterAttackedEvent(ACreatureObject owner, ACreatureObject attacker) => new AiEnv(owner)
        {
            m_attacker = attacker,
            m_eventTarget = attacker
        };

        public static AiEnv OnLeaveTalkedByUserEvent(ACreatureObject owner, PlayerObject player) => new AiEnv(owner)
        {
            m_talker = player,
            m_eventTarget = player
        };

        public static AiEnv OnEnterAbnormalStateEvent(ACreatureObject owner, AbnormalState status) => new AiEnv(owner)
        {
            m_abnormalState = status
        };

        public static AiEnv OnLeaveAbnormalStateEvent(ACreatureObject owner, AbnormalState status) => new AiEnv(owner)
        {
            m_abnormalState = status
        };
        #endregion
        public ACreatureObject GetWho(TargetIndicator who)
        {
            switch (who)
            {
                case TargetIndicator.ObjiSeen:
                    return m_seen;
                case TargetIndicator.ObjiSelf:
                    return m_owner;
                case TargetIndicator.ObjiFriend:
                    return m_friend;
                case TargetIndicator.ObjiCurTarget:
                    return m_owner.Target as ACreatureObject;
                case TargetIndicator.ObjiTalker:
                    return m_talker;
                case TargetIndicator.ObjiCaster:
                    return m_caster;
                case TargetIndicator.ObjiAttacker:
                    return m_attacker;
                case TargetIndicator.ObjiKiller:
                    return m_killer;
                case TargetIndicator.NpciSelf:
                    return m_owner;
                case TargetIndicator.ObjiFleeFrom:
                    return m_eventTarget;
                case TargetIndicator.ObjiMessageParam:
                    return m_aiMessage?.ParamObject ?? null;
                case TargetIndicator.ObjiMessageSender:
                    return m_aiMessage?.Sender ?? null;
                case TargetIndicator.ObjiEventTarget:
                    return m_eventTarget;
                case TargetIndicator.ObjiPartyMember:
                    return m_partyMember;
            }
            return null;
        }

        public PlayerObject GetUser(UserIndicator user)
        {
            switch (user)
            {
                case UserIndicator.UseriEventTarget:
                    return m_eventTarget as PlayerObject;
                case UserIndicator.UseriEventMaker:
                    return m_eventTarget as PlayerObject;
                case UserIndicator.UseriSeen:
                    return m_seen as PlayerObject;
                case UserIndicator.UseriAttacker:
                    return m_attacker as PlayerObject;
                case UserIndicator.UseriCaster:
                    return m_caster as PlayerObject;
                case UserIndicator.UseriKiller:
                    return m_killer as PlayerObject;
                case UserIndicator.UseriTalker:
                    return m_talker as PlayerObject;
                case UserIndicator.UseriMaster:
                    if (m_owner is NpcObject)
                    {
                        return ((NpcObject)m_owner).Master;
                    }
                    return null;
                default:
                    return null;
            }
        }
        public ACreatureObject GetAttacker(AttackerIndicator attacker)
        {
            switch (attacker)
            {
                case AttackerIndicator.AttackeriRandomOne:
                    return m_owner.AttackController.RandomAggroCreature;
                case AttackerIndicator.AttackeriRandomOneExceptCurrentTarget:
                    break;
                case AttackerIndicator.AttackeriHasMostHp:
                    return m_owner.AttackController.MostHp;
                case AttackerIndicator.AttackeriHasLowestHp:
                    var aggroCreatures = m_owner.AttackController.AggroCreatures;
                    var creatures = aggroCreatures.Where(a => a.CreatureStats.HealthPercent < m_owner.CreatureStats.HealthPercent);
                    ACreatureObject aggroCreature = null;

                    if (creatures.Count() > 0)
                    {
                        aggroCreature = creatures.ElementAt(Utility.Random.Next(creatures.Count()));
                    }

                    return aggroCreature;
                case AttackerIndicator.AttackeriSecondHating:
                    return m_owner.AttackController.SecondHated;
                case AttackerIndicator.AttackeriThirdHating:
                    return m_owner.AttackController.ThirdHated;
            }
            return null;
        }

        public bool IsUserClass(ClassIndicator classIndicator, PlayerClass playerClass)
        {
            switch (classIndicator)
            {
                case ClassIndicator.ClassiRanger:
                    return playerClass == PlayerClass.Ranger;
                case ClassIndicator.ClassiAssassin:
                    return playerClass == PlayerClass.Assassin;
                case ClassIndicator.ClassiMageGroup:
                    return playerClass == PlayerClass.Wizard || playerClass == PlayerClass.Elementalist || playerClass == PlayerClass.Mage;
                case ClassIndicator.ClassiClericGroup:
                    return playerClass == PlayerClass.Priest || playerClass == PlayerClass.Chanter || playerClass == PlayerClass.Cleric;
                case ClassIndicator.ClassiChanter:
                    return playerClass == PlayerClass.Chanter;
                case ClassIndicator.ClassiPriest:
                    return playerClass == PlayerClass.Priest;
                case ClassIndicator.ClassiWarriorGroup:
                    return playerClass == PlayerClass.Knight || playerClass == PlayerClass.Fighter || playerClass == PlayerClass.Warrior;
                case ClassIndicator.ClassiKnight:
                    return playerClass == PlayerClass.Knight;
                case ClassIndicator.ClassiFighter:
                    return playerClass == PlayerClass.Fighter;
                case ClassIndicator.ClassiScoutGroup:
                    return playerClass == PlayerClass.Ranger || playerClass == PlayerClass.Assassin || playerClass == PlayerClass.Scout;
                case ClassIndicator.ClassiMeleeGroup:
                    return playerClass == PlayerClass.Ranger || playerClass == PlayerClass.Assassin || playerClass == PlayerClass.Scout ||
                        playerClass == PlayerClass.Knight || playerClass == PlayerClass.Fighter || playerClass == PlayerClass.Warrior || 
                        playerClass == PlayerClass.Rider;
                case ClassIndicator.ClassiCasterGroup:
                    return playerClass == PlayerClass.Priest || playerClass == PlayerClass.Chanter || playerClass == PlayerClass.Cleric ||
                        playerClass == PlayerClass.Wizard || playerClass == PlayerClass.Elementalist || playerClass == PlayerClass.Mage ||
                        playerClass == PlayerClass.Gunner || playerClass == PlayerClass.Engineer ||
                        playerClass == PlayerClass.Bard || playerClass == PlayerClass.Artist;
                case ClassIndicator.ClassiWizard:
                    return playerClass == PlayerClass.Wizard;
                case ClassIndicator.ClassiElementalist:
                    return playerClass == PlayerClass.Elementalist;
                case ClassIndicator.ClassiEngineerGroup:
                    return playerClass == PlayerClass.Gunner || playerClass == PlayerClass.Rider || playerClass == PlayerClass.Engineer;
                case ClassIndicator.ClassiRider:
                    return playerClass == PlayerClass.Rider;
                case ClassIndicator.ClassiGunner:
                    return playerClass == PlayerClass.Gunner;
                case ClassIndicator.ClassiArtistGroup:
                    return playerClass == PlayerClass.Bard || playerClass == PlayerClass.Artist;
                case ClassIndicator.ClassiBard:
                    return playerClass == PlayerClass.Bard;
                case ClassIndicator.ClassiNone:
                    return true;
                default:
                    return false;
            }
        }
    }
}
