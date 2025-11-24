using GameWorldServer.Network.Aion.Server;
using QuestCore.Enums;
using QuestCore.Templates.Actions;

namespace GameWorldServer.Model.Quests.Templates.Actions
{
    public class GameSetQuestState : SetQuestState
    {
        public override void DoAction(params object[] objects)
        {
            QuestEnv env = objects[0] as QuestEnv;
            env.PlayerQuest.State = State;

            env.Owner.SendPacket(new SP_QuestAction(QuestAction.Steps, env.PlayerQuest));
        }
    }
}
