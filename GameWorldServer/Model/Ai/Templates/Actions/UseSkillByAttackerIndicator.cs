using AiCore;
using AiCore.Enums;
using AiCore.Templates.Actions;
using Common.Utilities;
using GameWorldServer.Helpers;
using GameWorldServer.Model.Ai.Npc;
using GameWorldServer.Model.AionObject.VisibleObjects.Controllers.Observer;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures;

namespace GameWorldServer.Model.Ai.Templates.Actions
{
    public class GameUseSkillByAttackerIndicator : UseSkillByAttackerIndicator
    {
        public override void DoAction(AiAction aiAction, params object[] objects)
        {
            NpcAi npcAi = objects[0] as NpcAi;
            AiEnv env = objects[1] as AiEnv;
            npcAi.UseSkillByAttackerIndicator(env, AttackerIndicator, Skill, RestrictedRange);
            var target = env.GetAttacker(AttackerIndicator);
            if (target != null && target is ACreatureObject)
            {
                if (RestrictedRange && !GameMathHelper.IsInAttackRange(npcAi.Owner, target)) return;
                int index;
                switch (Skill)
                {
                    case AiCore.Templates.Enums.SkillIndicator.SkilliNone:
                        npcAi.Owner.AttackController.AttackTarget(target);
                        return;
                    case AiCore.Templates.Enums.SkillIndicator.SkilliAnySkill:
                        index = Utility.Random.Next(0, npcAi.NpcOwner.NpcTemplate.NpcSkills.Length);
                        break;
                    default:
                        index = (int)Skill;
                        break;
                }
                var skillData = npcAi.NpcOwner.NpcTemplate.NpcSkills[index];
                if (skillData != null)
                {
                    if (npcAi.Owner.CreatureController.UseSkill(target.ObjectId, skillData.SkillName, skillData.SkillLevel))
                    {
                        if (aiAction != null)
                        {
                            aiAction.Status = AiActionStatus.Running;
                            npcAi.Owner.ObserverController.AddObserver(ActionObserver.CreateSkillEndAction(s => aiAction.Status = AiActionStatus.Success));
                        }
                        npcAi.SkillCountIncreases(Skill);
                    }
                    else if (aiAction != null)
                    {
                        aiAction.Status = AiActionStatus.Failed;
                    }
                }
                else if (aiAction != null)
                {
                    aiAction.Status = AiActionStatus.Failed;
                }
            }
            else if (aiAction != null)
            {
                aiAction.Status = AiActionStatus.Failed;
            }
        }
        public override void DoBreakAction(AiAction aiAction, params object[] objects)
        {
            NpcAi npcAi = objects[0] as NpcAi;
            npcAi.Owner.CreatureController.CancelCast();
        }
    }
}
