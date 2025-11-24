using QuestCore.Templates.Actions;

namespace GameWorldServer.Model.Quests.Templates.Actions
{
    public class GameCloseDialog : CloseDialog
    {
        public override void DoAction(params object[] objects)
        {
            QuestEnv env = objects[0] as QuestEnv;
            env.Owner.ShowHtmlPage(0);
        }
    }
}
