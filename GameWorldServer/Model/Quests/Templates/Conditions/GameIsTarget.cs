using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs;
using QuestCore.Templates.Conditions;

namespace GameWorldServer.Model.Quests.Templates.Conditions
{
    public class GameIsTarget : IsTarget
    {
        public override bool Validation(params object[] objects)
        {
            QuestEnv env = objects[0] as QuestEnv;
            if (env.Owner.Target != null && WhoName == env.Owner.Target.Name)
            {
                return true;
            }
            return false;
        }
    }
}
