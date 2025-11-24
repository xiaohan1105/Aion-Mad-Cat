using AiCore;
using AiCore.Enums;
using AiCore.Templates.Actions;
using AiCore.Templates.Enums;
using Common.Utilities;
using GameWorldServer.Model.Ai.Npc;
using GameWorldServer.Model.Ai.Services;
using GameWorldServer.Model.AionObject.VisibleObjects.Controllers.Observer;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures;

namespace GameWorldServer.Model.Ai.Templates.Actions
{
    public class GameAttackMostHating : AttackMostHating
    {
        public override void DoAction(AiAction aiAction, params object[] objects)
        {
            NpcAi npcAi = objects[0] as NpcAi;
            if (Skill == SkillIndicator.SkilliNone)
            {
                aiAction.Status = AiActionStatus.Running;
                AiAttackService.StartAttack(npcAi);
            }
            else
            {
                var target = npcAi.Owner.AttackController.MostHated;
                if (target != null && target is ACreatureObject)
                {
                    int index;
                    switch (Skill)
                    {
                        case SkillIndicator.SkilliNone:
                            npcAi.Owner.AttackController.AttackTarget(target);
                            return;
                        case SkillIndicator.SkilliAnySkill:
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
        }
        public override void DoBreakAction(AiAction aiAction, params object[] objects)
        {
            NpcAi npcAi = objects[0] as NpcAi;
            npcAi.Owner.CreatureController.CancelCast();
            npcAi.NpcOwner.NpcAttackController.StopAttack();
        }
    }
}
