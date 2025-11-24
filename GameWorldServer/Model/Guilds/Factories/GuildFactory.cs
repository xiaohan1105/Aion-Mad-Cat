using GameWorldServer.Factories;

namespace GameWorldServer.Model.Guilds.Factories
{
    public class GuildFactory
    {
        public static Guild CreateGuild(string guildName)
        {
            return new Guild((uint)GameIdFactory.Instance.NextId(GameIdStorageType.Guilds), guildName);
        }
    }
}
