using AiCore.Enums;
using AiCore.Templates.Enums;
using Common.Utilities;
using GameWorldServer.Helpers;
using GameWorldServer.Model.Ai.Npc;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Ai.Services;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs;
using GameWorldServer.Model.World.Services;
using GameWorldServer.Tasks.Manager;

namespace GameWorldServer.Model.Ai.Services
{
    public sealed class AiAttackService
    {
        public static void StartAttack(ANpcAi npcAi, ACreatureObject target = null)
        {
            if (npcAi.IsInState(CreatureAiState.Attack)) return;

            NpcObject owner = npcAi.NpcOwner;
            if (!npcAi.IsInState(CreatureAiState.Flee))
            {
                owner.NpcMoveController.StoreStep();
            }

            if (target == null && owner.AttackController.MostHated != null) target = owner.AttackController.MostHated;
            if (target == null) return;

            npcAi.AddAction(a => owner.NpcAttackController.StartAttack(target), EventActionCategory.Direct,
            a => owner.AttackController.StopAttack());
        }

        public static void ScheduleNextAttack(ANpcAi npcAi)
        {
            var delay = npcAi.NpcOwner.NpcAttackController.NextAttackInterval;
            if (npcAi.NpcOwner.NpcAttackController.IsNextAttackScheduled)
            {
                ThreadPoolManager.Schedule($"{npcAi.Owner.Name} {npcAi.Owner.ObjectId} SimpleCheckedAttackAction", () =>
                {
                    if (!npcAi.NpcOwner?.NpcAttackController.IsNextAttackScheduled ?? false)
                        AttackAction(npcAi);
                }, delay);
                return;
            }
            npcAi.NpcOwner.NpcAttackController.NextAttackTime = Utility.CurrentUnixMillisec + delay;
            if (delay > 0)
                ThreadPoolManager.Schedule($"{npcAi.Owner.Name} {npcAi.Owner.ObjectId} SimpleAttackAction", () => AttackAction(npcAi), delay);
            else
                AttackAction(npcAi);
        }
        public static void AttackAction(ANpcAi npcAi)
        {
            if (!npcAi.IsInState(CreatureAiState.Attack)) return;
            var npc = npcAi.NpcOwner;
            var target = npc.CreatureTarget;

            if (npc.IsCasting) return;

            if (target != null && !target.CreatureStats.AlreadyDespawn)
            {
                if (!npc.CanSee(target) || !WorldService.Instance.CanSee(npc, target) || CheckGiveupDistance(npcAi))//TODO delete check geo when the Path Finding
                {
                    npc.CreatureController.CancelCast();
                    GiveupAttack(npcAi);
                    return;
                }
                if (GameMathHelper.IsInAttackRange(npc, target))
                {
                    npc.AttackController.AttackTarget(target);
                    npc.NpcAttackController.UpdateLastAttackTime();
                    npc.NpcAttackController.UpdateNextAttackTime();
                    return;
                }
                if (npcAi.NpcOwner.SupportedMove)
                {
                    AiWalkService.GotoTarget(npcAi);
                    return;
                }
            }
            GiveupAttack(npcAi);
        }
        public static void CheckAggro(ANpcAi npcAi)
        {
            npcAi.Owner.NearbyList.DoOnAllCreatures(c =>
            {
                if (CheckAggro(npcAi, c))
                {
                    StartAttack(npcAi, c);
                    return false;
                }
                return true;
            });
        }
        public static bool CheckAggro(ANpcAi npcAi, ACreatureObject creature)
        {
            NpcObject owner = npcAi.NpcOwner;

            if (npcAi.IsInState(CreatureAiState.Attack))
            {
                return false;
            }

            if (creature.CreatureStats.AlreadyDespawn)
            {
                return false;
            }

            if (!owner.CanSee(creature))
            {
                return false;
            }

            if (!owner.WorldPosition.LevelRegion.IsActive)
            {
                return false;
            }

            if (GameMathHelper.IsInAngle(owner, creature, owner.NpcTemplate.SensoryRange, owner.NpcTemplate.SensoryAngle))
            {
                if (CheckAggroRelation(owner, creature))//TODO can see
                {
                    return true;
                }
            }
            return false;
        }
        public static bool CheckAggroRelation(NpcObject owner, ACreatureObject creature)
        {
            if (owner.IsAggressive(creature))
            {
                //if (creature.Level - owner.Level <= 10)//TODO Lvl range
                //{
                //    return true;
                //}
                return true;
            }
            return false;
        }
        public static bool CheckGiveupDistance(ANpcAi npcAi)
        {
            NpcObject npc = npcAi.NpcOwner;
            if (npc.Target == null) return true;
            float distanceToTarget = GameMathHelper.GetDistance(npc, npc.Target);
            if (distanceToTarget > 50)//TODO Can't see
            {
                return true;
            }
            float distanceToSp = GameMathHelper.GetDistance(npc, npc.SpawnPoint);
            if (distanceToSp > 150)
            {
                return true;
            }
            return false;
        }
        public static void GiveupAttack(ANpcAi npcAi)
        {
            var target = npcAi.Owner.CreatureTarget;

            if (target == null)
            {
                AiWalkService.StopWalking(npcAi);
                return;
            }
            npcAi.AddAction(a =>
            {
                npcAi.NpcOwner.AttackController.StopAttack();
                npcAi.Owner.CreatureController.FleeFrom(target);
            }, EventActionCategory.Direct);
        }
    }
}
