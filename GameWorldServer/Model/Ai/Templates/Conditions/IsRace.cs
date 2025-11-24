using AiCore.Templates.Conditions;
using GameWorldServer.Model.AionObject;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures;
using System;
using System.Xml.Serialization;
using GameWorldServer.Model.Ai.Npc;

namespace GameWorldServer.Model.Ai.Templates.Conditions
{
    public class GameIsRace : IsRace
    {
        public override bool Validation(params object[] objects)
        {
            NpcAi npcAi = objects[0] as NpcAi;
            AiEnv env = objects[1] as AiEnv;
            AAionObject target = env.GetWho(From);
            if (target is ACreatureObject)
                return ((ACreatureObject)target).Race.ToString().Equals(RaceType, StringComparison.OrdinalIgnoreCase);
            return false;
        }
    }
}
