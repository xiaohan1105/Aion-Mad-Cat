using AiCore.Templates.Conditions;
using Common.Utilities;
using System.Xml.Serialization;

namespace GameWorldServer.Model.Ai.Templates.Conditions
{
    public class GameIsEventSkillId : IsEventSkillId
    {
        public override bool Validation(params object[] objects)
        {
            AiEnv env = objects[1] as AiEnv;
            if (env.Skill != null)
            {
                return env.Skill.Template.Name == Utility.Normalize(SkillId);
            }
            return false;
        }
    }
}
