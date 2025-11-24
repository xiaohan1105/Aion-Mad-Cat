using AiCore.Templates.Conditions;
using GameWorldServer.Model.Ai.Npc;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;

namespace GameWorldServer.Model.Ai.Templates.Conditions
{
    public class GameIsUserLevel : IsUserLevel
    {
        public override bool Validation(params object[] objects)
        {
            NpcAi npcAi = objects[0] as NpcAi;
            AiEnv env = objects[1] as AiEnv;
            PlayerObject target = env.GetUser(User);
            return target.Level >= LevelMin && target.Level <= LevelMax;
        }
    }
}
