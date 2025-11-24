using Common.Database;
using Common.Database.Attributes;
using Common.Database.Enums;
using GameWorldServer.Factories;
using GameWorldServer.Model.AionObject.Items.Enums;
using System;
using System.Collections.Generic;

namespace GameWorldServer.Database.Model
{
    [DbTable("items")]
    public class DBItem : DbData
    {
        #region Variables
        protected uint m_objectId;
        protected uint m_playerId;
        protected int m_accountId;
        protected uint? m_guildId;
        protected int m_templateId;
        protected int m_modelId = 0;
        protected int? m_compoundId = null;
        protected long m_count = 1;
        protected int? m_color = null;
        protected DateTime? m_colorExpires = null;
        protected string m_creatorName = "";
        protected DateTime? m_expireTime = null;
        protected bool m_soulBound = false;
        protected EquipmentSlot m_equipSlot = EquipmentSlot.None;
        protected bool m_equiped = false;
        protected short m_slot = -1;
        protected StorageType m_storageType = StorageType.Cube;
        protected byte m_enchantLevel = 0;
        protected byte m_authorizeLevel = 0;
        protected byte m_maxEnchantBonus = 0;
        protected byte m_optionSlotBonus = 0;
        protected byte m_compoundOptionSlotBonus = 0;
        protected int? m_enchantSkillBoost;
        protected byte m_enchantSkillBoostLvl;
        protected byte m_reductLevel;
        #endregion
        #region Column properties
        [DbPrimaryKey]
        [DbIdLock(GameIdStorageType.Items)]
        [DbColumn("object_id")]
        public uint ObjectId { get => m_objectId; set { m_objectId = value; } }
        [DbForeignKey(typeof(DBPlayer), "id", ForeignKeyType.OnDeleteCascade, ForeignKeyType.OnUpdateCascade)]
        [DbColumn("player_id")]
        public uint PlayerId { get => m_playerId; set { m_playerId = value; OnPropertyChanged(); } }
        [DbColumn("account_id")]
        [DbDefaultValue(null)]
        public int AccountId { get => m_accountId; set { m_accountId = value; OnPropertyChanged(); } }
        [DbForeignKey(typeof(DBGuild), "id", ForeignKeyType.OnDeleteCascade, ForeignKeyType.OnUpdateCascade)]
        [DbColumn("guild_id")]
        [DbDefaultValue(null)]
        public uint? GuildId { get => m_guildId; set { m_guildId = value; OnPropertyChanged(); } }
        [DbColumn("template_id")]
        public int TemplateId { get => m_templateId; set { m_templateId = value; OnPropertyChanged(); } }
        [DbColumn("model_id")]
        public int ModelId { get => m_modelId == 0 ? TemplateId : m_modelId; set { m_modelId = value; OnPropertyChanged(); } }
        [DbColumn("compound_id")]
        [DbDefaultValue(null)]
        public int? CompoundId { get => m_compoundId; set { m_compoundId = value; OnPropertyChanged(); } }
        [DbColumn("count")]
        [DbDefaultValue(1)]
        public long Count { get => m_count; set { m_count = value; OnPropertyChanged(); } }
        [DbColumn("color")]
        [DbDefaultValue(null)]
        public int? Color { get => m_color; set { m_color = value; OnPropertyChanged(); } }
        [DbColumn("color_expires")]
        [DbDefaultValue(null)]
        public DateTime? ColorExpires { get => m_colorExpires; set { m_colorExpires = value; OnPropertyChanged(); } }
        [DbColumn("creator_name")]
        [DbDefaultValue(null)]
        public string CreatorName { get => m_creatorName; set { m_creatorName = value; OnPropertyChanged(); } }
        [DbColumn("expire_time")]
        [DbDefaultValue(null)]
        public DateTime? ExpireTime { get => m_expireTime; set { m_expireTime = value; OnPropertyChanged(); } }
        [DbColumn("soul_bound")]
        [DbDefaultValue(0)]
        public bool SoulBound { get => m_soulBound; set { m_soulBound = value; OnPropertyChanged(); } }
        [DbColumn("equip_slot")]
        public EquipmentSlot EquipSlot { get => m_equipSlot; set { m_equipSlot = value; OnPropertyChanged(); } }
        [DbColumn("slot")]
        public short Slot { get => m_slot; set { m_slot = value; OnPropertyChanged(); } }
        [DbColumn("storage")]
        [DbDefaultValue(0)]
        public StorageType StorageType { get => m_storageType; set { m_storageType = value; OnPropertyChanged(); } }
        [DbColumn("enchant_level")]
        [DbDefaultValue(0)]
        public byte EnchantLevel { get => m_enchantLevel; set { m_enchantLevel = value; OnPropertyChanged(); } }
        [DbColumn("authorize_level")]
        [DbDefaultValue(0)]
        public byte AuthorizeLevel { get => m_authorizeLevel; set { m_authorizeLevel = value; OnPropertyChanged(); } }
        [DbColumn("max_enchant_bonus")]
        [DbDefaultValue(0)]
        public byte MaxEnchantBonus { get => m_maxEnchantBonus; set { m_maxEnchantBonus = value; OnPropertyChanged(); } }
        [DbColumn("option_slot_bonus")]
        [DbDefaultValue(0)]
        public byte OptionSlotBonus { get => m_optionSlotBonus; set { m_optionSlotBonus = value; OnPropertyChanged(); } }
        [DbColumn("compound_option_slot_bonus")]
        [DbDefaultValue(0)]
        public byte CompoundOptionSlotBonus { get => m_optionSlotBonus; set { m_optionSlotBonus = value; OnPropertyChanged(); } }
        [DbColumn("enchant_skill_boost")]
        [DbDefaultValue(null)]
        public int? EnchantSkillBoost { get => m_enchantSkillBoost; set { m_enchantSkillBoost = value; OnPropertyChanged(); } }
        [DbColumn("enchant_skill_boost_lvl")]
        [DbDefaultValue(0)]
        public byte EnchantSkillBoostLvl { get => m_enchantSkillBoostLvl; set { m_enchantSkillBoostLvl = value; OnPropertyChanged(); } }
        [DbColumn("reduct_level")]
        [DbDefaultValue(0)]
        public byte ReductLevel { get => m_reductLevel; set { m_reductLevel = value; OnPropertyChanged(); } }
        #endregion
        public DBItem() : base()
        {

        }

        public DBItem(uint objectId, uint playerId, int templateId) : base()
        {
            m_objectId = objectId;
            m_playerId = playerId;
            m_templateId = templateId;
        }
    }
}
