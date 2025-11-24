using GameWorldServer.Model.Quests.Services;
using QuestCore.Templates.Actions;

namespace GameWorldServer.Model.Quests.Templates.Actions
{
    public class GameStartQuest : StartQuest
    {
        public override void DoAction(params object[] objects)
        {
            QuestService.StartQuest(((QuestEnv)objects[0]).Owner, QuestId.HasValue ? QuestId.Value : ((QuestEnv)objects[0]).QuestId);
        }
    }
}
