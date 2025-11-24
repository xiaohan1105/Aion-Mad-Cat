using Common.Database;
using Common.Database.Attributes;
using Common.Database.Enums;
using Common.Models.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Enums;
using GameWorldServer.Model.Guilds.Enums;
using System;

namespace GameWorldServer.Database.Model
{
    [DbTable("guild_join_reguests")]
    public class DBGuildJoinRequest : DbData
    {
        #region Variables
        protected uint m_guildId;
        protected uint m_playerId;
        protected string m_playerName;
        protected PlayerClass m_class;
        protected Race m_race;
        protected Gender m_gender;
        protected long m_experience;
        protected string m_playerMessage;
        protected GuildJoinRequestState m_state;
        protected DateTime m_time;
        #endregion
        #region Properties        
        [DbPrimaryKey]
        [DbForeignKey(typeof(DBGuild), "id", ForeignKeyType.OnDeleteCascade, ForeignKeyType.OnUpdateCascade)]
        [DbColumn("guild_id")]
        public uint GuildId { get => m_guildId; set => m_guildId = value; }
        [DbPrimaryKey]
        [DbForeignKey(typeof(DBPlayer), "id", ForeignKeyType.OnDeleteCascade, ForeignKeyType.OnUpdateCascade)]
        [DbColumn("player_id")]
        public uint PlayerId { get => m_playerId; set => m_playerId = value; }
        [DbJoin(typeof(DBPlayer), "name")]
        public string PlayerName { get => m_playerName; set => m_playerName = value; }
        [DbJoin(typeof(DBPlayer), "class")]
        public PlayerClass Class { get => m_class; set => m_class = value; }
        [DbJoin(typeof(DBPlayer), "race")]
        public Race Race { get => m_race; set => m_race = value; }
        [DbJoin(typeof(DBPlayer), "gender")]
        public Gender Gender { get => m_gender; set => m_gender = value; }
        [DbJoin(typeof(DBPlayer), "experience")]
        public long Experience { get => m_experience; set => m_experience = value; }
        [DbColumn("player_message")]
        public string PlayerMessage { get => m_playerMessage; set => m_playerMessage = value; }
        [DbColumn("state")]
        public GuildJoinRequestState State { get => m_state; set { m_state = value; OnPropertyChanged(); } }
        [DbColumn("time")]
        public DateTime Time { get => m_time; set => m_time = value; }
        #endregion
        public DBGuildJoinRequest() : base()
        {

        }

        public DBGuildJoinRequest(uint guildId, uint playerId, string playerMessage) : base()
        {
            m_guildId = guildId;
            m_playerId = playerId;
            m_playerMessage = playerMessage;
            m_state = GuildJoinRequestState.None;
        }
    }
}
