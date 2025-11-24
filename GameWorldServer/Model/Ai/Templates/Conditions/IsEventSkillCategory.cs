using AiCore.Templates.Conditions;
using System.Xml.Serialization;
using System.Linq;
using GameWorldServer.Model.AionObject.Effects.Enums;
using AiCore.Templates.Enums;
using GameWorldServer.Model.Ai.Npc;

namespace GameWorldServer.Model.Ai.Templates.Conditions
{
    public class GameIsEventSkillCategory : IsEventSkillCategory
    {
        public override bool Validation(params object[] objects)
        {
            NpcAi npcAi = objects[0] as NpcAi;
            AiEnv env = objects[1] as AiEnv;
            if (env.Skill != null)
            {
                switch (SkillCategory)
                {
                    case SkillCategoryCondition.SkillctgPhysicalDebuff:
                    //return npcAi.Skill.Template.Effects.Count(e => e.EffectType.IsHeal()) > 0; TODO
                    case SkillCategoryCondition.SkillctgMentalDebuff:
                    //return npcAi.Skill.Template.Effects.Count(e => e.) > 0; TODO
                    case SkillCategoryCondition.SkillctgChainSkill:
                    //return npcAi.Skill.Template.ch TODO
                    case SkillCategoryCondition.SkillctgHeal:
                        return env.Skill.Template.Effects.Count(e => e.EffectType.IsHeal()) > 0;
                }
            }
            return false;
        }
    }
}
