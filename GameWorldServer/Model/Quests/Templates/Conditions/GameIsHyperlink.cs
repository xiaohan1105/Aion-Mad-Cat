using QuestCore.Templates.Conditions;

namespace GameWorldServer.Model.Quests.Templates.Conditions
{
    public class GameIsHyperlink : IsHyperlink
    {
        public override bool Validation(params object[] objects)
        {
            QuestEnv env = objects[0] as QuestEnv;
            return LinkName == env.HyperLink.Name;
        }
    }
}
