using GameWorldServer.Model.Ai.Npc;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs.Summons;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs.Controllers
{
    public class SummonedController<T> : NpcController where T : VisibleObject
    {
        public SummonedObject<T> Summoned => (SummonedObject<T>)m_owner;
        public SummonedController(ANpcAi npcAi) : base(npcAi)
        {
        }
        public override void OnBeforeSpawn()
        {
            if (Summoned.Creator is ACreatureObject creature)
            {
                creature.CreatureController.OnSpawnSummonedObject((SummonedObject<ACreatureObject>)(object)Summoned);
            }
            base.OnBeforeSpawn();
        }
        public override void OnDespawn()
        {
            if (Summoned.Creator is ACreatureObject creature)
            {
                creature.CreatureController.OnDespawnSummonedObject((SummonedObject<ACreatureObject>)(object)Summoned);
            }
            base.OnDespawn();
        }
    }
}
