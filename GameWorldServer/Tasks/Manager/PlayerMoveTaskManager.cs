using GameWorldServer.Model.AionObject.VisibleObjects.Creatures;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using System.Collections.Concurrent;

namespace GameWorldServer.Tasks.Manager
{
    public sealed class PlayerMoveTaskManager : APeriodicTaskManager
    {
        static PlayerMoveTaskManager m_instance = null;
        static readonly object m_padlock = new object();
        public static PlayerMoveTaskManager Instance
        {
            get
            {
                lock (m_padlock)
                {
                    if (m_instance == null)
                    {
                        m_instance = new PlayerMoveTaskManager();
                    }
                    return m_instance;
                }
            }
        }

        readonly ConcurrentDictionary<uint, ACreatureObject> m_movingPlayerCharacters;

        public PlayerMoveTaskManager() : base(200)
        {
            m_movingPlayerCharacters = new ConcurrentDictionary<uint, ACreatureObject>();
        }

        public void Add(ACreatureObject creature)
        {
            m_movingPlayerCharacters.TryAdd(creature.ObjectId, creature);
        }
        public void Remove(ACreatureObject creature)
        {
            m_movingPlayerCharacters.TryRemove(creature.ObjectId, out _);
        }
        public override void Run()
        {
            foreach (var item in m_movingPlayerCharacters)
            {
                item.Value.CreatureController.CreatureMoveController.MoveToDestination();
            }
        }
    }
}
