using AiCore.Templates.Conditions;
using GameWorldServer.Model.Ai.Npc;
using System.Xml.Serialization;

namespace GameWorldServer.Model.Ai.Templates.Conditions
{
    public class GameHasAttackDamageFlag : HasAttackDamageFlag
    {
        public override bool Validation(params object[] objects)
        {
            NpcAi npcAi = objects[0] as NpcAi;
            AiEnv env = objects[1] as AiEnv;
            return false;
        }
    }
}
