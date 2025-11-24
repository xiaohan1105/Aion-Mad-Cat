using AiCore.Templates.Conditions;
using GameWorldServer.Model.Ai.Npc;

namespace GameWorldServer.Model.Ai.Templates.Conditions
{
    public class GameSetFlagVar : SetFlagVar
    {
        public override bool Validation(params object[] objects)
        {
            NpcAi npcAi = objects[0] as NpcAi;
            return npcAi.SetFlagVar(FlagvarIndicator, true);
        }
    }
}
