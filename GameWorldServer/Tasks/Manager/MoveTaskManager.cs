using AiCore.Enums;
using GameWorldServer.Model.Ai;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures;
using System.Collections.Concurrent;
using System.Collections.Generic;

namespace GameWorldServer.Tasks.Manager
{
    public sealed class MoveTaskManager : APeriodicTaskManager
    {
        static MoveTaskManager _instance = null;
        static readonly object _padlock = new object();
        public static MoveTaskManager Instance
        {
            get
            {
                lock (_padlock)
                {
                    if (_instance == null)
                    {
                        _instance = new MoveTaskManager();
                    }
                    return _instance;
                }
            }
        }
        readonly ConcurrentDictionary<uint, ACreatureObject> m_movingCreatures;
        readonly TargetArrivedManager m_targetArrivedManager;
        readonly TargetTooFarManager m_targetTooFarManager;
        public MoveTaskManager() : base(100)
        {
            m_movingCreatures = new ConcurrentDictionary<uint, ACreatureObject>();
            m_targetArrivedManager = new TargetArrivedManager();
            m_targetTooFarManager = new TargetTooFarManager();
        }
        public void Add(ACreatureObject creature)
        {
            m_movingCreatures.TryAdd(creature.ObjectId, creature);
        }
        public void Remove(ACreatureObject creature)
        {
            m_movingCreatures.TryRemove(creature.ObjectId, out _);
        }
        public override void Run()
        {
            ACreatureObject creature;
            List<ACreatureObject> arrivedCharacters = new List<ACreatureObject>();
            List<ACreatureObject> followingCharacters = new List<ACreatureObject>();
            foreach (var item in m_movingCreatures)
            {
                creature = item.Value;
                creature.MoveController.MoveToDestination();

                if (creature.MoveController.IsDestinationArrived())
                {
                    arrivedCharacters.Add(creature);
                    m_movingCreatures.Remove(item.Key, out _);
                }
                else
                {
                    followingCharacters.Add(creature);
                }
            }
            m_targetArrivedManager.Execute(arrivedCharacters);
            m_targetTooFarManager.Execute(followingCharacters);
        }
    }
    class TargetArrivedManager : AFIFOExecutableQueue<ACreatureObject>
    {
        protected override void ExecuteFirst(ACreatureObject creature)
        {
            creature.MoveController.OnArrivalMove();
        }
    }
    class TargetTooFarManager : AFIFOExecutableQueue<ACreatureObject>
    {
        protected override void ExecuteFirst(ACreatureObject creature)
        {
            creature.CreatureController.CreatureAi.OnGeneralEvent(CreatureAiGeneralEvent.MoveValidate, AiEnv.Default(creature));
        }
    }
}
