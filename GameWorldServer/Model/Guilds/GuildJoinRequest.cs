using GameWorldServer.Database.Model;
using GameWorldServer.Model.Guilds.Enums;
using System;

namespace GameWorldServer.Model.Guilds
{
    public class GuildJoinRequest
    {
        #region Variables
        protected DBGuildJoinRequest m_dBGuildJoinRequest;
        #endregion
        #region Properties
        public DBGuildJoinRequest DBGuildJoinRequest => m_dBGuildJoinRequest;
        public uint GuildId => m_dBGuildJoinRequest.GuildId;
        public uint PlayerId => m_dBGuildJoinRequest.PlayerId;
        public string PlayerMessage => m_dBGuildJoinRequest.PlayerMessage;
        public GuildJoinRequestState State { get => m_dBGuildJoinRequest.State; set => m_dBGuildJoinRequest.State = value;  }
        public DateTime Time => m_dBGuildJoinRequest.Time;
        #endregion
        public GuildJoinRequest(DBGuildJoinRequest dBGuildJoinRequest)
        {
            m_dBGuildJoinRequest = dBGuildJoinRequest;
        }
        public GuildJoinRequest(uint guildId, uint playerId, string playerMessage)
        {
            m_dBGuildJoinRequest = new DBGuildJoinRequest(guildId, playerId, playerMessage);
        }
    }
}
