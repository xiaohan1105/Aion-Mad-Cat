using Common.Database;
using Common.Database.Attributes;
using Common.Database.Enums;
using GameWorldServer.Model.Guilds.Enums;

namespace GameWorldServer.Database.Model
{
    [DbTable("guild_emblems")]
    public class DBGuildEmblem : DbData
    {
        #region Variables
        protected uint m_guildId;
        protected byte m_emblemId;
        protected GuildEmblemType m_type;
        protected byte m_colorR;
        protected byte m_colorG;
        protected byte m_colorB;
        protected byte[] m_customImageData;
        #endregion
        #region Properties
        [DbPrimaryKey]
        [DbForeignKey(typeof(DBGuild), "id", ForeignKeyType.OnDeleteCascade, ForeignKeyType.OnUpdateCascade)]
        [DbColumn("guild_id")]
        public uint GuildId { get => m_guildId; set { m_guildId = value; } }
        [DbColumn("emblem_id")]
        public byte EmblemId { get => m_emblemId; set { m_emblemId = value; OnPropertyChanged(); } }
        [DbColumn("type")]
        public GuildEmblemType Type { get => m_type; set { m_type = value; OnPropertyChanged(); } }
        [DbColumn("color_r")]
        [DbDefaultValue(0)]
        public byte ColorR { get => m_colorR; set { m_colorR = value; OnPropertyChanged(); } }
        [DbColumn("color_g")]
        [DbDefaultValue(0)]
        public byte ColorG { get => m_colorG; set { m_colorG = value; OnPropertyChanged(); } }
        [DbColumn("color_b")]
        [DbDefaultValue(0)]
        public byte ColorB { get => m_colorB; set { m_colorB = value; OnPropertyChanged(); } }
        [DbColumn("custom_img_data")]
        [DbDefaultValue(null)]
        public byte[] CustomImageData { get => m_customImageData; set { m_customImageData = value; OnPropertyChanged(); } }
        #endregion
        public DBGuildEmblem() : base()
        {

        }

        public DBGuildEmblem(uint guildId) : base()
        {
            m_guildId = guildId;
            m_emblemId = 0;
            m_type = GuildEmblemType.Default;
            m_colorR = 0;
            m_colorG = 0;
            m_colorB = 0;
            m_customImageData = null;
        }

        public DBGuildEmblem(uint guildId, byte emblemId, GuildEmblemType type, byte colorR, byte colorG, byte colorB, byte[] customImageData) : base()
        {
            m_guildId = guildId;
            m_emblemId = emblemId;
            m_type = type;
            m_colorR = colorR;
            m_colorG = colorG;
            m_colorB = colorB;
            m_customImageData = customImageData;
        }
    }
}
