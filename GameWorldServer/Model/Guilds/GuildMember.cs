using GameWorldServer.Database.Model;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Templates;
using GameWorldServer.Model.Guilds.Enums;

namespace GameWorldServer.Model.Guilds
{
    public class GuildMember
    {
        #region Variables
        protected DBGuildMember m_dBGuildMember;
        protected PlayerTemplate m_playerTemplate;
        protected PlayerObject m_player;
        #endregion
        #region Properties
        public DBGuildMember DBGuildMember => m_dBGuildMember;
        public uint GuildId => m_dBGuildMember.GuildId;
        public uint PlayerId => m_dBGuildMember.PlayerId; 
        public PlayerTemplate PlayerTemplate => m_playerTemplate; 
        public PlayerObject Player 
        { 
            get => m_player; 
            set 
            {
                m_player = value;
                if (m_player != null)
                    m_playerTemplate = m_player.PlayerTemplate;
            } 
        }
        public string Name => m_playerTemplate.Name;
        public PlayerClass Class => m_playerTemplate.Class;
        public Race Race => m_playerTemplate.Race;
        public byte Level => m_playerTemplate.Level;
        public int WorldId => m_playerTemplate.WorldId;
        public string Nickname { get => m_dBGuildMember.Nickname; set { m_dBGuildMember.Nickname = value; } }
        public string SelfInfo { get => m_dBGuildMember.SelfInfo; set { m_dBGuildMember.SelfInfo = value; } }
        public GuildMemberRank Rank { get => m_dBGuildMember.Rank; set { m_dBGuildMember.Rank = value; } }
        public bool Online => m_player != null;
        #endregion
        public GuildMember(DBGuildMember dBLegionMember, PlayerTemplate template)
        {
            m_dBGuildMember = dBLegionMember;
            m_playerTemplate = template;
            m_player = null;
        }
        public GuildMember(uint guildId, PlayerTemplate template, GuildMemberRank rank = GuildMemberRank.Volunteer, string nickname = "", string selfinfo = "")
        {
            m_dBGuildMember = new DBGuildMember(guildId, template.Id, rank, nickname, selfinfo);
            m_playerTemplate = template;
            m_player = null;
        }
        public GuildMember(uint guildId, PlayerObject player, GuildMemberRank rank = GuildMemberRank.Volunteer, string nickname = "", string selfinfo = "")
        {
            m_dBGuildMember = new DBGuildMember(guildId, player.ObjectId, rank, nickname, selfinfo);
            Player = player;
        }

        public void SetRemoved()
        {
            m_dBGuildMember.GuildId = 0;
        }
    }
}
