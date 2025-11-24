using Common.Database;
using GameWorldServer.Database.Model;
using GameWorldServer.Factories;

namespace GameWorldServer.Database
{
    public class GameDbCollection : DbCollection<GameIdStorageType, GameIdFactory, GameDbCollection>
    {
        #region Variables
        protected DbSet<DBPlayer, GameIdStorageType, GameIdFactory> m_players;
        protected DbSet<DBAppearance> m_appearances;
        protected DbSet<DBAbyssRank> m_abyssRanks;
        protected DbSet<DBClientSetting> m_clientSettngs;
        protected DbSet<DBItem, GameIdStorageType, GameIdFactory> m_items;
        protected DbSet<DBItemStone> m_itemStones;
        protected DbSet<DBIdianStone> m_itemIdianStones;
        protected DbSet<DBGodStone> m_itemGodStones;
        protected DbSet<DBItemEnchantmentRandomRange> m_itemEnchantmentRandomRange;
        protected DbSet<DBPlayerQuest> m_quests;
        protected DbSet<DBPlayerSkill> m_skills;
        protected DbSet<DBPlayerSkinSkill> m_skinSkills;
        protected DbSet<DBFriend> m_friends;
        protected DbSet<DBPlayerCp> m_creationPoints;
        protected DbSet<DBPlayerRecipe> m_recipes;
        protected DbSet<DBPlayerTitle> m_titles;
        protected DbSet<DBPlayerAnimation> m_animations;
        protected DbSet<DBBindPosition> m_bindPositions;
        protected DbSet<DBPet, GameIdStorageType, GameIdFactory> m_pets;
        protected DbSet<DBFamiliar, GameIdStorageType, GameIdFactory> m_familiars;
        protected DbSet<DBBrokerItem> m_brokerItems;
        protected DbSet<DBPlayerLuna> m_lunas;
        protected DbSet<DBPlayerLunaCost> m_lunaCosts;
        protected DbSet<DBBoard> m_borards;
        protected DbSet<DBMail, GameIdStorageType, GameIdFactory> m_mails;
        #region Guild
        protected DbSet<DBGuild, GameIdStorageType, GameIdFactory> m_guilds;
        protected DbSet<DBGuildAnnouncement> m_guildAnnouncements;
        protected DbSet<DBGuildEmblem> m_guildEmlems;
        protected DbSet<DBGuildHistory> m_guildHistories;
        protected DbSet<DBGuildJoinRequest> m_guildJoinRequests;
        protected DbSet<DBGuildMember> m_guildMembers;
        #endregion
        #endregion
        #region Protected
        public DbSet<DBPlayer, GameIdStorageType, GameIdFactory> Players => m_players;
        public DbSet<DBAppearance> Appearances => m_appearances;
        public DbSet<DBAbyssRank> AbyssRanks => m_abyssRanks;
        public DbSet<DBClientSetting> ClientSettings => m_clientSettngs;
        public DbSet<DBItem, GameIdStorageType, GameIdFactory> Items => m_items;
        public DbSet<DBItemStone> ItemStones => m_itemStones;
        public DbSet<DBIdianStone> ItemIdianStones => m_itemIdianStones;
        public DbSet<DBGodStone> ItemGodStones => m_itemGodStones;
        public DbSet<DBItemEnchantmentRandomRange> ItemEnchantmentRandomRanges => m_itemEnchantmentRandomRange;
        public DbSet<DBPlayerQuest> Quests => m_quests;
        public DbSet<DBPlayerSkill> Skills => m_skills;
        public DbSet<DBPlayerSkinSkill> SkinSkills => m_skinSkills;
        public DbSet<DBFriend> Friends => m_friends;
        public DbSet<DBPlayerCp> CreationPoints => m_creationPoints;
        public DbSet<DBPlayerRecipe> Recipes => m_recipes;
        public DbSet<DBPlayerTitle> Titles => m_titles;
        public DbSet<DBPlayerAnimation> Animations => m_animations;
        public DbSet<DBBindPosition> BindPositions => m_bindPositions;
        public DbSet<DBPet, GameIdStorageType, GameIdFactory> Pets => m_pets;
        public DbSet<DBFamiliar, GameIdStorageType, GameIdFactory> Familiars => m_familiars;
        public DbSet<DBBrokerItem> BrokerItems => m_brokerItems;
        public DbSet<DBPlayerLuna> Lunas => m_lunas;
        public DbSet<DBPlayerLunaCost> LunaCosts => m_lunaCosts;
        public DbSet<DBBoard> Boards => m_borards;
        public DbSet<DBMail, GameIdStorageType, GameIdFactory> Mails => m_mails;
        #region Guild
        public DbSet<DBGuild, GameIdStorageType, GameIdFactory> Guilds => m_guilds;
        public DbSet<DBGuildAnnouncement> GuildAnnouncements => m_guildAnnouncements;
        public DbSet<DBGuildEmblem> GuildEmblems => m_guildEmlems;
        public DbSet<DBGuildHistory> GuildHistories => m_guildHistories;
        public DbSet<DBGuildJoinRequest> GuildJoinRequests => m_guildJoinRequests;
        public DbSet<DBGuildMember> GuildMembers => m_guildMembers;
        #endregion
        #endregion
        public GameDbCollection()
        {
            m_players = new DbSet<DBPlayer, GameIdStorageType, GameIdFactory>();
            m_appearances = new DbSet<DBAppearance>();
            m_abyssRanks = new DbSet<DBAbyssRank>();
            m_clientSettngs = new DbSet<DBClientSetting>();
            m_items = new DbSet<DBItem, GameIdStorageType, GameIdFactory>();
            m_itemStones = new DbSet<DBItemStone>();
            m_itemIdianStones = new DbSet<DBIdianStone>();
            m_itemGodStones = new DbSet<DBGodStone>();
            m_itemEnchantmentRandomRange = new DbSet<DBItemEnchantmentRandomRange>();
            m_quests = new DbSet<DBPlayerQuest>();
            m_skills = new DbSet<DBPlayerSkill>();
            m_skinSkills = new DbSet<DBPlayerSkinSkill>();
            m_friends = new DbSet<DBFriend>();
            m_creationPoints = new DbSet<DBPlayerCp>();
            m_recipes = new DbSet<DBPlayerRecipe>();
            m_titles = new DbSet<DBPlayerTitle>();
            m_animations = new DbSet<DBPlayerAnimation>();
            m_bindPositions = new DbSet<DBBindPosition>();
            m_pets = new DbSet<DBPet, GameIdStorageType, GameIdFactory>();
            m_familiars = new DbSet<DBFamiliar, GameIdStorageType, GameIdFactory>();
            m_brokerItems = new DbSet<DBBrokerItem>();
            m_lunas = new DbSet<DBPlayerLuna>();
            m_lunaCosts = new DbSet<DBPlayerLunaCost>();
            m_borards = new DbSet<DBBoard>();
            m_mails = new DbSet<DBMail, GameIdStorageType, GameIdFactory>();

            m_guilds = new DbSet<DBGuild, GameIdStorageType, GameIdFactory>();
            m_guildAnnouncements = new DbSet<DBGuildAnnouncement>();
            m_guildEmlems = new DbSet<DBGuildEmblem>();
            m_guildHistories = new DbSet<DBGuildHistory>();
            m_guildJoinRequests = new DbSet<DBGuildJoinRequest>();
            m_guildMembers = new DbSet<DBGuildMember>();
        }
    }
}
