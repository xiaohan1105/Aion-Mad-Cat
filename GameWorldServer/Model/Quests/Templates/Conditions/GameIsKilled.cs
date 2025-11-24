using QuestCore.Templates.Conditions;

namespace GameWorldServer.Model.Quests.Templates.Conditions
{
    public class GameIsKilled : IsKilled
    {
        public override bool Validation(params object[] objects)
        {
            QuestEnv env = objects[0] as QuestEnv;
            if (env.EventObject != null && WhoNames.Contains(env.EventObject.Name))
            {
                return true;
            }
            return false;
        }
    }
}
