using AiCore;
using AiCore.Templates.Actions;
using GameWorldServer.Model.Ai.Npc;
using MathCore;

namespace GameWorldServer.Model.Ai.Templates.Actions
{
    public class GameSpawn : Spawn
    {
        public override void DoAction(AiAction aiAction, params object[] objects)
        {
            NpcAi npcAi = objects[0] as NpcAi;
            npcAi.Spawn(SpawnId, NpcNameId, NumToSpawn, SpawnLocationType, new Vector3F(X, Y, Z), Dir, SpawnRange, LiveTime, DespawnAtAttackState, IsAerialSpawn, PathName);
        }
    }
}
