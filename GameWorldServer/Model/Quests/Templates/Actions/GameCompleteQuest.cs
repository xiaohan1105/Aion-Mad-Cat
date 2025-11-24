using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Quests.Services;
using QuestCore.Templates.Actions;

namespace GameWorldServer.Model.Quests.Templates.Actions
{
    public class GameCompleteQuest : CompleteQuest
    {
        public override void DoAction(params object[] objects)
        {
            QuestService.FinishQuest(((QuestEnv)objects[0]).Owner, ((QuestEnv)objects[0]).PlayerQuest);//TODO
        }
    }
}
