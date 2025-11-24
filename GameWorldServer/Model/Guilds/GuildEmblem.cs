using GameWorldServer.Database.Model;
using GameWorldServer.Model.Guilds.Enums;

namespace GameWorldServer.Model.Guilds
{
    public class GuildEmblem
    {
        #region Variables
        protected DBGuildEmblem m_dBGuildEmblem;
        #endregion
        #region Properties
        public DBGuildEmblem DBGuildEmblem => m_dBGuildEmblem;
        public uint LegionId => m_dBGuildEmblem.GuildId;
        public byte EmblemId { get => m_dBGuildEmblem.EmblemId; set { m_dBGuildEmblem.EmblemId = value; } }
        public GuildEmblemType Type { get => m_dBGuildEmblem.Type; set { m_dBGuildEmblem.Type = value; } }
        public byte ColorR { get => m_dBGuildEmblem.ColorR; set { m_dBGuildEmblem.ColorR = value; } }
        public byte ColorG { get => m_dBGuildEmblem.ColorG; set { m_dBGuildEmblem.ColorG = value; } }
        public byte ColorB { get => m_dBGuildEmblem.ColorB; set { m_dBGuildEmblem.ColorB = value; } }
        public byte[] CustomImageData { get => m_dBGuildEmblem.CustomImageData; set { m_dBGuildEmblem.CustomImageData = value; } }
        #endregion
        public GuildEmblem(DBGuildEmblem dBLegionEmblem)
        {
            m_dBGuildEmblem = dBLegionEmblem;
        }
        public GuildEmblem(uint guildId)
        {
            m_dBGuildEmblem = new DBGuildEmblem(guildId);
        }
        public GuildEmblem(uint guildId, byte emblemId, GuildEmblemType type = GuildEmblemType.Default, byte colorR = 0, byte colorG = 0, byte colorB = 0, byte[] customImageData = null)
        {
            m_dBGuildEmblem = new DBGuildEmblem(guildId, emblemId, type, colorR, colorG, colorB, customImageData);
        }
    }
}
