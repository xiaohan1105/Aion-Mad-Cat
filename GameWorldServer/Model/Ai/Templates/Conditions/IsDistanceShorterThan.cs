using GameWorldServer.Helpers;
using AiCore.Templates.Conditions;
using GameWorldServer.Model.AionObject;
using GameWorldServer.Model.AionObject.VisibleObjects;
using System.Xml.Serialization;
using GameWorldServer.Model.Ai.Npc;

namespace GameWorldServer.Model.Ai.Templates.Conditions
{
    public class GameIsDistanceShorterThan : IsDistanceShorterThan
    {
        public override bool Validation(params object[] objects)
        {
            NpcAi npcAi = objects[0] as NpcAi;
            AiEnv env = objects[1] as AiEnv;
            AAionObject target = env.GetWho(Who);
            if (target is VisibleObject)
                return GameMathHelper.GetDistance(npcAi.Owner, target as VisibleObject) < Distance;
            return false;
        }
    }
}
