using AiCore.Templates.Conditions;
using GameWorldServer.Model.Ai.Npc;

namespace GameWorldServer.Model.Ai.Templates.Conditions
{
    public class GameIsSkillCountLeft : IsSkillCountLeft
    {
        public override bool Validation(params object[] objects)
        {
            return ((NpcAi)objects[0]).GetSkillCount(Skill) == 0;
        }
    }
}
