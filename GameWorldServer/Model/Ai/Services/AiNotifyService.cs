using AiCore.Enums;
using GameWorldServer.Helpers;
using GameWorldServer.Model.Ai;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Skills;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Ai.Services
{
    public sealed class AiNotifyService
    {
        public static void OnMove(ACreatureAi aCreatureAi)
        {
            int limit = aCreatureAi.Owner.WorldPosition.WorldId == 400010000 ? 200 : int.MaxValue;
            bool isUser = aCreatureAi.Owner is PlayerObject;
            aCreatureAi.Owner.NearbyList.DoOnAllNpcs((npc) =>
            {
                if (!npc.CreatureStats.AlreadyDespawn)
                {
                    if (isUser)
                    {
                        if (!npc.NpcNearbyList.IsInSensoryArea(aCreatureAi.Owner.ObjectId))
                        {
                            if (GameMathHelper.IsInAngle(npc, aCreatureAi.Owner, npc.NpcTemplate.SensoryRange, npc.NpcTemplate.SensoryAngle))
                            {
                                npc.NpcNearbyList.AddSensoryArea(aCreatureAi.Owner.ObjectId);
                                npc.NpcController.CreatureAi.OnUserEvent(CreatureAiUserEvent.UserEnterSensoryArea, AiEnv.OnUserEnterSensoryAreaEvent(npc, aCreatureAi.Owner as PlayerObject));
                                npc.NpcController.CreatureAi.OnUserEvent(CreatureAiUserEvent.SeeUser, AiEnv.OnSeeUserEvent(npc, aCreatureAi.Owner as PlayerObject));
                            }
                        }
                        else
                        {
                            if (!GameMathHelper.IsInAngle(npc, aCreatureAi.Owner, npc.NpcTemplate.SensoryRange, npc.NpcTemplate.SensoryAngle))
                            {
                                npc.NpcNearbyList.RemoveSensoryArea(aCreatureAi.Owner.ObjectId);
                                npc.NpcController.CreatureAi.OnUserEvent(CreatureAiUserEvent.UserLeaveSensoryArea, AiEnv.OnUserLeaveSensoryAreaEvent(npc, aCreatureAi.Owner as PlayerObject));
                            }
                            else
                            {
                                npc.NpcController.CreatureAi.OnUserEvent(CreatureAiUserEvent.SeeUserMove, AiEnv.OnSeeUserMoveEvent(npc, aCreatureAi.Owner as PlayerObject));
                            }
                        }
                    }
                    else
                    {
                        if (!npc.NpcNearbyList.IsInSensoryArea(aCreatureAi.Owner.ObjectId))
                        {
                            if (GameMathHelper.IsInAngle(npc, aCreatureAi.Owner, npc.NpcTemplate.SensoryRange, npc.NpcTemplate.SensoryAngle))
                            {
                                npc.NpcNearbyList.AddSensoryArea(aCreatureAi.Owner.ObjectId);
                                npc.NpcController.CreatureAi.OnCreatureEvent(CreatureAiEvent.SeeNpc, AiEnv.OnSeeNpcEvent(npc, aCreatureAi.Owner));
                            }
                        }
                        else
                        {
                            if (!GameMathHelper.IsInAngle(npc, aCreatureAi.Owner, npc.NpcTemplate.SensoryRange, npc.NpcTemplate.SensoryAngle))
                            {
                                npc.NpcNearbyList.RemoveSensoryArea(aCreatureAi.Owner.ObjectId);
                            }
                            else
                            {
                                npc.NpcController.CreatureAi.OnCreatureEvent(CreatureAiEvent.SeeNpcMove, AiEnv.OnSeeNpcMoveEvent(npc, aCreatureAi.Owner));
                            }
                        }
                    }
                }
            }, limit);
        }
        public static void OnEnterAttackState(ACreatureAi aCreatureAi, ACreatureObject attacker)
        {
            aCreatureAi.OnGeneralEvent(CreatureAiGeneralEvent.EnterAttackState, AiEnv.OnEnterAttackStateEvent(aCreatureAi.Owner, attacker));

            if (aCreatureAi.Owner is NpcObject)
            {
                ((NpcObject)aCreatureAi.Owner).Party?.DoOnAllMember(n =>
                {
                    n.CreatureController.CreatureAi.OnCreatureEvent(CreatureAiEvent.PartyMbrEnterAttackState, AiEnv.OnPartyMbrEnterAttackStateEvent(n, aCreatureAi.Owner, null));
                });
            }

            aCreatureAi.Owner.NearbyList.DoOnAllNpcs((npc) =>
            {
                if (!npc.CreatureStats.AlreadyDespawn && npc.IsFriend(aCreatureAi.Owner))
                {
                    npc.CreatureController.CreatureAi.OnCreatureEvent(CreatureAiEvent.FriendEnterAttackState, AiEnv.OnFriendEnterAttackStateEvent(npc, aCreatureAi.Owner, null));
                }
            });
        }
        public static void OnAttacked(ACreatureAi attackedAi, ACreatureObject attacker)
        {
            attackedAi.OnCreatureEvent(CreatureAiEvent.Attacked, AiEnv.OnAttackedEvent(attackedAi.Owner, attacker));

            if (attackedAi.Owner is NpcObject)
            {
                ((NpcObject)attackedAi.Owner).Party?.DoOnAllMember(n =>
                {
                    n.CreatureController.CreatureAi.OnCreatureEvent(CreatureAiEvent.PartyMbrAttacked, AiEnv.OnPartyMbrAttackedEvent(n, attackedAi.Owner, attacker));
                });
            }

            if (attackedAi.Owner is PlayerObject)
            {
                var summon = ((PlayerObject)attackedAi.Owner).PlayerController.Summon;
                summon?.CreatureController.CreatureAi.OnCreatureEvent(CreatureAiEvent.MasterAttacked, AiEnv.OnMasterAttackedEvent(summon, attacker));
            }

            attackedAi.Owner.NearbyList.DoOnAllNpcs((npc) =>
            {
                if (!npc.CreatureStats.AlreadyDespawn)
                {
                    npc.NpcController.CreatureAi.OnCreatureEvent(CreatureAiEvent.SeeAttacked, AiEnv.OnSeeAttackedEvent(npc, attackedAi.Owner, attacker));
                    if (npc.IsFriend(attackedAi.Owner))
                    {
                        npc.NpcController.CreatureAi.OnCreatureEvent(CreatureAiEvent.SeeFriendAttacked, AiEnv.OnSeeFriendAttackedEvent(npc, attackedAi.Owner, attacker));
                    }
                }
            });

            if (attacker is NpcObject)
            {
                ((NpcObject)attacker).Party?.DoOnAllMember(n =>
                {
                    n.CreatureController.CreatureAi.OnCreatureEvent(CreatureAiEvent.PartyMbrAttacking, AiEnv.OnPartyMbrAttackingEvent(n, attacker));
                });
            }

            attacker.NearbyList.DoOnAllNpcs((npc) =>
            {
                if (!npc.CreatureStats.AlreadyDespawn && npc.IsFriend(attacker))
                {
                    npc.NpcController.CreatureAi.OnCreatureEvent(CreatureAiEvent.SeeFriendAttacking, AiEnv.OnSeeFriendAttackingEvent(npc, attacker));
                }
            });
        }
        public static void OnSpelled(ACreatureAi attackedAi, SkillObject skill)
        {
            attackedAi.OnGeneralEvent(CreatureAiGeneralEvent.Spelled, AiEnv.OnSpelledEvent(attackedAi.Owner, skill));

            if (attackedAi.Owner is NpcObject)
            {
                ((NpcObject)attackedAi.Owner).Party?.DoOnAllMember(n =>
                {
                    n.CreatureController.CreatureAi.OnGeneralEvent(CreatureAiGeneralEvent.PartyMbrSpelled, AiEnv.Default(n));//TODO
                });
            }

            if (attackedAi.Owner is PlayerObject)
            {
                var summon = ((PlayerObject)attackedAi.Owner).PlayerController.Summon;
                summon?.CreatureController.CreatureAi.OnGeneralEvent(CreatureAiGeneralEvent.SeeMasterSpelled, AiEnv.OnSeeMasterSpelledEvent(summon, skill));
            }

            attackedAi.Owner.NearbyList.DoOnAllNpcs((npc) =>
            {
                if (!npc.CreatureStats.AlreadyDespawn && npc.IsFriend(attackedAi.Owner))
                {
                    npc.CreatureController.CreatureAi.OnGeneralEvent(CreatureAiGeneralEvent.FriendSpelled, AiEnv.OnFriendSpelledEvent(npc, skill));
                }
            });
        }
        public static void OnSpell(ACreatureAi attackedAi, SkillObject skill)
        {
            attackedAi.Owner.NearbyList.DoOnAllNpcs((npc) =>
            {
                if (!npc.CreatureStats.AlreadyDespawn)
                {
                    npc.CreatureController.CreatureAi.OnGeneralEvent(CreatureAiGeneralEvent.SeeSpell, AiEnv.OnSeeSpellEvent(npc, skill));
                    if (npc.IsFriend(attackedAi.Owner))
                    {
                        npc.CreatureController.CreatureAi.OnGeneralEvent(CreatureAiGeneralEvent.FriendSpelling, AiEnv.OnFriendSpellingEvent(npc, skill));
                    }
                }
            });
        }
        public static void OnDie(ACreatureAi aCreatureAi, ACreatureObject killer)
        {
            aCreatureAi.OnGeneralEvent(CreatureAiGeneralEvent.Die, AiEnv.Default(aCreatureAi.Owner));

            if (killer is PlayerObject)
            {
                aCreatureAi.OnUserEvent(CreatureAiUserEvent.KilledByUser, AiEnv.OnKilledByUserEvent(aCreatureAi.Owner, killer as PlayerObject));
                aCreatureAi.Owner.NearbyList.DoOnAllNpcs((npc) =>
                {
                    if (!npc.CreatureStats.AlreadyDespawn && npc.IsFriend(aCreatureAi.Owner))
                    {
                        npc.CreatureController.CreatureAi.OnUserEvent(CreatureAiUserEvent.SeeFriendKilledByUser, AiEnv.OnSeeFriendKilledByUserEvent(npc, aCreatureAi.Owner, killer as PlayerObject));
                    }
                });
            }
            else
            {
                aCreatureAi.OnCreatureEvent(CreatureAiEvent.KilledByNpc, AiEnv.OnKilledByNpcEvent(aCreatureAi.Owner, killer as NpcObject));
            }
        }
    }
}
