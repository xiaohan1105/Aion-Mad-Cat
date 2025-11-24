using AiCore.Templates.Conditions;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using System.Xml.Serialization;
using GameWorldServer.Model.Ai.Npc;

namespace GameWorldServer.Model.Ai.Templates.Conditions
{
    public class GameIsUserClass : IsUserClass
    {
        public override bool Validation(params object[] objects)
        {
            NpcAi npcAi = objects[0] as NpcAi;
            AiEnv env = objects[1] as AiEnv;
            PlayerObject target = env.GetUser(User);
            return env.IsUserClass(Class, target.PlayerClass);
        }
    }
}
