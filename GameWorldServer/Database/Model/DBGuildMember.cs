using Common.Database;
using Common.Database.Attributes;
using Common.Database.Enums;
using GameWorldServer.Model.Guilds.Enums;

namespace GameWorldServer.Database.Model
{
    [DbTable("guild_members")]
    public class DBGuildMember : DbData
    {
        #region Variables
        protected uint m_guildId;
        protected uint m_playerId;
        protected string m_nickname;
        protected string m_selfInfo;
        protected GuildMemberRank m_rank;
        #endregion
        #region Properties       
        [DbPrimaryKey]
        [DbForeignKey(typeof(DBGuild), "id", ForeignKeyType.OnDeleteCascade, ForeignKeyType.OnUpdateCascade)]
        [DbColumn("guild_id")]
        public uint GuildId { get => m_guildId; set { m_guildId = value; OnPropertyChanged(); } }
        [DbPrimaryKey]
        [DbForeignKey(typeof(DBPlayer), "id", ForeignKeyType.OnDeleteCascade, ForeignKeyType.OnUpdateCascade)]
        [DbColumn("player_id")]
        public uint PlayerId { get => m_playerId; set { m_playerId = value; OnPropertyChanged(); } }
        [DbColumn("nickname")]
        public string Nickname { get => m_nickname; set { m_nickname = value; OnPropertyChanged(); } }
        [DbColumn("self_info")]
        public string SelfInfo { get => m_selfInfo; set { m_selfInfo = value; OnPropertyChanged(); } }
        [DbColumn("rank")]
        public GuildMemberRank Rank { get => m_rank; set { m_rank = value; OnPropertyChanged(); } }
        #endregion
        public DBGuildMember() : base()
        {
        }

        public DBGuildMember(uint guildId, uint playerId, GuildMemberRank rank, string nickname, string selfInfo) : base()
        {
            m_guildId = guildId;
            m_playerId = playerId;
            m_rank = rank;
            m_nickname = nickname;
            m_selfInfo = selfInfo;
        }
    }
}
