using Common.Utilities;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Services;
using System;
using System.Collections.Concurrent;

namespace GameWorldServer.Tasks.Manager
{
    public class PlayerStoreTaskManager : APeriodicTaskManager
    {
        static PlayerStoreTaskManager m_instance = null;
        static readonly object m_padlock = new object();
        public static PlayerStoreTaskManager Instance
        {
            get
            {
                lock (m_padlock)
                {
                    if (m_instance == null)
                    {
                        m_instance = new PlayerStoreTaskManager();
                    }
                    return m_instance;
                }
            }
        }

        readonly ConcurrentDictionary<uint, PlayerObject> m_players;

        public PlayerStoreTaskManager() : base(1000 * 60)//1 mins for development
        {
            m_players = new ConcurrentDictionary<uint, PlayerObject>();
        }

        public void Add(PlayerObject player)
        {
            m_players.TryAdd(player.ObjectId, player);
        }
        public void Remove(PlayerObject player)
        {
            m_players.TryRemove(player.ObjectId, out _);
        }
        public override void Run()
        {
            foreach (var item in m_players)
            {
                PlayerService.StorePlayer(item.Value);
                Log.Debug($"Storage player: {item.Value.Name} time: {DateTime.Now}");
            }
        }
    }
}
