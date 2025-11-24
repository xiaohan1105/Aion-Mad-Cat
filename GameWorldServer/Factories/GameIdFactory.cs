using Common.IdFactory;
using System.Collections.Generic;

namespace GameWorldServer.Factories
{
    public class GameIdFactory : IdFactory<GameIdStorageType, GameIdFactory>
    {
        public GameIdFactory() : base()
        {
            m_storages.Add(GameIdStorageType.Players, new IdStorage(1000000, int.MaxValue, GameIdStorageType.Players.ToString()));
            m_storages.Add(GameIdStorageType.Items, new IdStorage(1000000, int.MaxValue, GameIdStorageType.Items.ToString()));
            m_storages.Add(GameIdStorageType.Mails, new IdStorage(1000000, int.MaxValue, GameIdStorageType.Mails.ToString()));
            m_storages.Add(GameIdStorageType.SkillEffects, new IdStorage(int.MinValue, int.MaxValue, GameIdStorageType.SkillEffects.ToString()));
            m_storages.Add(GameIdStorageType.Observers, new IdStorage(int.MinValue, int.MaxValue, GameIdStorageType.Observers.ToString()));
            m_storages.Add(GameIdStorageType.Teams, new IdStorage(1000000, int.MaxValue, GameIdStorageType.Teams.ToString()));
            m_storages.Add(GameIdStorageType.Guilds, new IdStorage(1000000, int.MaxValue, GameIdStorageType.Guilds.ToString()));
        }
    }
    public enum GameIdStorageType
    {
        Guilds,
        Players,
        Items,
        Mails,

        SkillEffects,
        Teams,
        Observers
    }
}
