using AiCore.Templates.Conditions;
using GameWorldServer.Model.Ai.Npc;

namespace GameWorldServer.Model.Ai.Templates.Conditions
{
    public class GameAddIntvar : AddIntvar
    {
        public override bool Validation(params object[] objects)
        {
            NpcAi npcAi = objects[0] as NpcAi;
            int newValue = npcAi.GetIntVar(IntvarIndicator) + VarToAdd;
            npcAi.SetIntVar(IntvarIndicator, newValue);
            if (newValue <= LowerBound && newValue >= UpperBound)
            {
                return BeTrueOnlyWhenHitTheBound ? newValue == UpperBound || newValue == LowerBound : true;
            }
            return false;
        }
    }
}
