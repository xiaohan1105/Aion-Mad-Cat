using AiCore.Templates.Conditions;
using GameWorldServer.Model.AionObject;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs;

namespace GameWorldServer.Model.Ai.Templates.Conditions
{
    public class GameIsNpcState : IsNpcState
    {
        public override bool Validation(params object[] objects)
        {
            AiEnv env = objects[1] as AiEnv;
            AAionObject target = env.GetWho(Who);
            if (target is NpcObject)
            {
                return ((NpcObject)target).NpcController.NpcAi.IsInState(State);
            }
            return false;
        }
    }
}
