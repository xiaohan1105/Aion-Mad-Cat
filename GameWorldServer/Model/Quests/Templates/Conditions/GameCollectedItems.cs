using QuestCore.Templates.Conditions;

namespace GameWorldServer.Model.Quests.Templates.Conditions
{
    public class GameCollectedItems : CollectedItems
    {
        public override bool Validation(params object[] objects)
        {
            QuestEnv env = objects[0] as QuestEnv;
            return false;
        }
    }
}
