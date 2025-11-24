using AiCore.Templates.Conditions;
using GameWorldServer.Model.AionObject;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures;
using System.Xml.Serialization;
using GameWorldServer.Model.Ai.Npc;

namespace GameWorldServer.Model.Ai.Templates.Conditions
{
    public class GameIsHpInBoundary : IsHpInBoundary
    {
        public override bool Validation(params object[] objects)
        {
            NpcAi npcAi = objects[0] as NpcAi;
            AiEnv env = objects[1] as AiEnv;
            AAionObject target = env.GetWho(Who);
            if (target is ACreatureObject)
                return ((ACreatureObject)target).CreatureStats.HealthPercent < LessThan && ((ACreatureObject)target).CreatureStats.HealthPercent > LargerThan;
            return false;
        }
    }
}
