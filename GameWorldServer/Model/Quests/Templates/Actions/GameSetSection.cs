using GameWorldServer.Network.Aion.Server;
using QuestCore.Enums;
using QuestCore.Templates.Actions;

namespace GameWorldServer.Model.Quests.Templates.Actions
{
    public class GameSetSection : SetSection
    {
        public override void DoAction(params object[] objects)
        {
            QuestEnv env = objects[0] as QuestEnv;
            env.PlayerQuest.SetSection(Value, Index);

            env.Owner.SendPacket(new SP_QuestAction(QuestAction.Steps, env.PlayerQuest));
            if (env.PlayerQuest.State == QuestState.Succeed || env.PlayerQuest.State == QuestState.Reward)
                env.Owner.PlayerController.UpdateWorldQuests();
        }
    }
}
