using AiCore.Templates.Conditions;
using GameWorldServer.Model.Ai.Npc;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using System.Xml.Serialization;

namespace GameWorldServer.Model.Ai.Templates.Conditions
{
    public class GameIsUser : IsUser
    {
        public override bool Validation(params object[] objects)
        {
            NpcAi npcAi = objects[0] as NpcAi;
            AiEnv env = objects[1] as AiEnv;
            return env.GetWho(ObjIndicator) is PlayerObject;
        }
    }
}
