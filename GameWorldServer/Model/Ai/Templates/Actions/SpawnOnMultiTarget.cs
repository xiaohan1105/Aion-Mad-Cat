using AiCore;
using AiCore.Templates.Actions;
using GameWorldServer.Model.Ai.Npc;

namespace GameWorldServer.Model.Ai.Templates.Actions
{
    public class GameSpawnOnMultiTarget : SpawnOnMultiTarget
    {
        public override void DoAction(AiAction aiAction, params object[] objects)
        {
            NpcAi npcAi = objects[0] as NpcAi;
            AiEnv env = objects[1] as AiEnv;
            npcAi.SpawnOnMultiTarget(SpawnId, NpcNameId, NumToSpawn, SpawnRange, LiveTime, DespawnAtAttackState, OrderInAttackerList, ValidDistance, AttackTargetAfterSpawn, HatePointsToAdd);
        }
    }
}
