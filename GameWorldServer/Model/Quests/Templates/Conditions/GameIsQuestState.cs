using QuestCore.Enums;
using QuestCore.Templates.Conditions;

namespace GameWorldServer.Model.Quests.Templates.Conditions
{
    public class GameIsQuestState : IsQuestState
    {
        public override bool Validation(params object[] objects)
        {
            QuestEnv env = objects[0] as QuestEnv;
            return (env.PlayerQuest == null ? QuestState.None : env.PlayerQuest.State) == State;
        }
    }
}
