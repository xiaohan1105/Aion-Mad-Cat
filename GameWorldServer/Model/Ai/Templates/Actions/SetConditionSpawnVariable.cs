using AiCore;
using AiCore.Templates.Actions;
using GameWorldServer.Model.Ai.Npc;
using GameWorldServer.Model.World.Services;

namespace GameWorldServer.Model.Ai.Templates.Actions
{
    public class GameSetConditionSpawnVariable : SetConditionSpawnVariable
    {
        public override void DoAction(AiAction aiAction, params object[] objects)
        {
            NpcAi npcAi = objects[0] as NpcAi;
            npcAi.Owner.WorldPosition.LevelInstance.ChangeSpawnConditionVariable(ValueName, Set);
        }
    }
}
