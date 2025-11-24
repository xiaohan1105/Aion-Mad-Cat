using AiCore;
using AiCore.Templates.Actions;
using GameWorldServer.Helpers;
using GameWorldServer.Model.Ai.Npc;
using GameWorldServer.Model.World.Services;

namespace GameWorldServer.Model.Ai.Templates.Actions
{
    public class GameSpawnOnTarget : SpawnOnTarget
    {
        public override void DoAction(AiAction aiAction, params object[] objects)
        {
            NpcAi npcAi = objects[0] as NpcAi;
            AiEnv env = objects[1] as AiEnv;
            npcAi.SpawnOnTarget(env, Target, SpawnId, NpcNameId, NumToSpawn, SpawnRange, LiveTime, DespawnAtAttackState, ValidDistance, AttackTargetAfterSpawn, HatePointsToAdd);
        }
    }
}
