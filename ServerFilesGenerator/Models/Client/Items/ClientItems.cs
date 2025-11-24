using ServerFilesGenerator.Models.Common;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;

namespace ServerFilesGenerator.Models.Client.Items
{
    [XmlRoot(ElementName = "client_items")]
    public class ClientItems : IGameWorldTemplateFile
    {
        [XmlElement(ElementName = "client_item")]
        public List<ItemTemplate> Templates;
        [XmlIgnore]
        string _name;
        public override int Size => Templates.Count;

        public override string Name => _name;

        public override void PostDeserialize(string name)
        {
            _name = name;
            foreach (ItemTemplate template in Templates)
            {
                template.PostDeserialize();
            }
        }
    }
    [XmlRoot("client_item")]
    public class ItemTemplate : IPostDeserializeAwareTemplate
    {
        static string[] RejectedElements = new string[] { "mesh", "mesh_change", "material", "dmg_decal", "icon_name", "blade_fx", "trail_tex", "equip_bone", "attack_gap", "ui_sound_type",
        "combat_equip_bone", "item_fx", "attack_fx", "combat_item_fx", "confirm_to_delete_cash_item", "quest_label", "ammo_bone", "ammo_fx", "ammo_speed", "trade_in_item_list", "default_color_m", "default_color_f",
        "visual_slot", "guild_level_permitted", "use_emblem", "quest", "tool_type", "motion_name", "category", "activation_mode", "use_fx", "use_fx_bone", "proc_fx", "doc_bg", "scale", "looting_fx_name", "custom_part_name",
        "difficulty", "equip_type", "wing_fx", "wing_sound", "use_notice" };

        [XmlElement("id")]
        public int ID;

        [XmlElement("name")]
        public string Name;

        [XmlElement("desc")]
        public string Description;

        [XmlElement("desc_long")]
        public string DescriptionEx;

        [XmlElement("desc_craftman")]
        public string DescriptionCraftman;

        [XmlElement("weapon_type")]
        public WeaponType WeaponType = WeaponType.NoWeapon;
        [XmlElement("armor_type")]
        public ArmorType ArmorType = ArmorType.NoArmor;
        [XmlElement("attack_type")]
        public AttackType AttackType = AttackType.Physical;
        [XmlElement("attack_delay")]
        public short AttackDelay;
        [XmlElement("attack_range")]
        public float AttackRange;
        [XmlElement("hit_count")]
        public byte HitCount;
        [XmlElement("item_type")]
        public ItemType ItemType;
        [XmlElement("price")]
        public long Price;
        [XmlElement("luna_price")]
        public long LunaPrice;
        [XmlElement("abyss_point")]
        public long PriceAbyss;
        [XmlElement("max_stack_count")]
        public int MaxStackCount;
        [XmlElement("equipment_slots")]
        public EquipmentSlot EquipmentSlot = EquipmentSlot.None;
        [XmlElement("min_damage")]
        public short DamageMin;
        [XmlElement("max_damage")]
        public short DamageMax;
        [XmlElement("quality")]
        public ItemQuality Quality;
        [XmlElement("level")]
        public byte Level;
        [XmlElement("basic_length")]
        public float BasicLength;
        [XmlElement("temporary_exchange_time")]
        public byte TemporaryExchangeTime;
        [XmlElement("cash_available_minute")]
        public int CashAvailableMinute;

        [XmlElement("burn_on_attack")]
        public short BurnOnAttack;
        [XmlElement("burn_on_defend")]
        public short BurnOnDefend;
        [XmlElement("charge_level")]
        public byte ChargeLevel;
        [XmlElement("charge_price1")]
        public float ChargePrice1;
        [XmlElement("charge_price2")]
        public float ChargePrice2;

        [XmlElement("abyss_item")]
        public string AbyssItem = "";
        [XmlElement("abyss_item_count")]
        public int AbyssItemCount;

        [XmlElement("extra_currency_item")]
        public string ExtraCurrencyItem;
        [XmlElement("extra_currency_item_count")]
        public int ExtraCurrencyItemCount;

        [XmlElement("price_per_use")]
        public byte PricePerUse;
        [XmlElement("activation_count")]
        public short ActivationCount;
        [XmlElement("extract_skin_type")]
        public byte ExtractSkinType;
        [XmlElement("expire_time")]
        public int ExpireTime;

        [XmlElement("unit_sell_count")]
        public ushort UnitSellCount;

        [XmlElement("activate_target")]
        public string ActivateTarget;
        [XmlElement("activate_target_race")]
        public string ActivateTargetRace;
        [XmlElement("target_item_level_min")]
        public byte TargetItemLevelMin;
        [XmlElement("target_item_level_max")]
        public byte TargetItemLevelMax;

        [XmlElement("area_to_use")]
        public string AreaToUse;
        [XmlElement("ownership_world")]
        public string OwnershipWorld;

        /// <summary>
        /// Teleport Scrolls
        /// </summary>
        [XmlElement("return_alias")]
        public string ReturnAlias = "none";
        [XmlElement("return_worldid")]
        public string ReturnWorldID;
        [XmlElement("multi_return_item")]
        public string MultiReturnItem;
        [XmlElement("round_return_item")]
        public XmlBoolean _roundReturnItem = XmlBoolean.FALSE;
        [XmlIgnore]
        public bool RoundReturnItem { get => (byte)_roundReturnItem == 1; }

        [XmlElement("auto_use_on_mail_get_item")]
        public XmlBoolean _autoUseOnMailGetItem = XmlBoolean.FALSE;
        [XmlIgnore]
        public bool AutoUseOnMailGetItem { get => (byte)_autoUseOnMailGetItem == 1; }

        [XmlElement("use_delay_type_id")]
        public int DelayID;
        [XmlElement("use_delay")]
        public int UseDelay;
        [XmlElement("casting_delay")]
        public int CastingDelay;

        [XmlElement("tag")]
        public string Tag;

        [XmlElement("booster_wing")]
        public bool BoosterWing = false;

        [XmlElement("bm_restrict_category")]
        public byte BM_RestrictCategory;

        // Permissions
        /// <summary>
        /// Permission defining if this item should be unique in storages.
        /// Default: false
        /// </summary>
        [XmlElement("lore")]
        public XmlBoolean _lore = XmlBoolean.FALSE;
        [XmlIgnore]
        public bool Lore { get => (byte)_lore == 1; }

        [XmlElement("item_highdeva")]
        public XmlBoolean _itemHighdeva = XmlBoolean.FALSE;
        [XmlIgnore]
        public bool ItemHighdeva { get => (byte)_itemHighdeva == 1; }

        /// <summary>
        /// Permission defining whether this item can be exchanged with other characters.
        /// Default: false
        /// </summary>
        [XmlElement("can_exchange")]
        public XmlBoolean _canExchange = XmlBoolean.FALSE;
        [XmlIgnore]
        public bool CanExchange { get => (byte)_canExchange == 1; }

        /// <summary>
        /// Permission defining whether this item can be selled to NPCs.
        /// Default: false
        /// </summary>
        [XmlElement("can_sell_to_npc")]
        public XmlBoolean _canSellToNpc = XmlBoolean.FALSE;
        [XmlIgnore]
        public bool CanSellToNpc { get => (byte)_canSellToNpc == 1; }

        /// <summary>
        /// Permissing defining if this item is storable in the character's WH.
        /// Default: false
        /// </summary>
        [XmlElement("can_deposit_to_character_warehouse")]
        public XmlBoolean _canStoreCharWH = XmlBoolean.FALSE;
        [XmlIgnore]
        public bool CanStoreCharWH { get => (byte)_canStoreCharWH == 1; }

        /// <summary>
        /// Permission defining if this item is storable in the character's Account WH.
        /// Default: false
        /// </summary>
        [XmlElement("can_deposit_to_account_warehouse")]
        public XmlBoolean _canStoreAccountWH = XmlBoolean.FALSE;
        [XmlIgnore]
        public bool CanStoreAccountWH { get => (byte)_canStoreAccountWH == 1; }

        /// <summary>
        /// Permission defining if this item is storable in the character's Legion WH.
        /// Default: false
        /// </summary>
        [XmlElement("can_deposit_to_guild_warehouse")]
        public XmlBoolean _canStoreGuildWH = XmlBoolean.FALSE;

        [XmlIgnore]
        public bool CanStoreGuildWH { get => (byte)_canStoreGuildWH == 1; }

        /// <summary>
        /// Permission defining if this item can be extracted using Extraction Tools.
        /// Default: false
        /// </summary>
        [XmlElement("breakable")]
        public XmlBoolean _breakable = XmlBoolean.FALSE;
        [XmlIgnore]
        public bool Breakable { get => (byte)_breakable == 1; }

        /// <summary>
        /// Permission defining if this item has to be soul bound.
        /// Default: false
        /// </summary>
        [XmlElement("soul_bind")]
        public XmlBoolean _soulBindRequired = XmlBoolean.FALSE;
        [XmlIgnore]
        public bool SoulBindRequired { get => (byte)_soulBindRequired == 1; }

        /// <summary>
        /// Permission defining if this item should be removed from character's storages when logging out.
        /// Default: false
        /// </summary>
        [XmlElement("remove_when_logout")]
        public XmlBoolean _removeWhenLogout = XmlBoolean.FALSE;
        [XmlIgnore]
        public bool RemoveWhenLogout { get => (byte)_removeWhenLogout == 1; }

        /// <summary>
        /// Permission defining if this item should be removed from character's storages when logging out.
        /// Default: false
        /// </summary>
        [XmlElement("can_exchange_only_guildmember")]
        public XmlBoolean _canExchangeOnlyGuildmember = XmlBoolean.FALSE;
        [XmlIgnore]
        public bool CanExchangeOnlyGuildmember { get => (byte)_canExchangeOnlyGuildmember == 1; }

        /// <summary>
        /// Permission defining which gender is allowed to own this item.
        /// Default: All
        /// </summary>
        [XmlElement("gender_permitted")]
        public Gender GenderPermitted;
        /// <summary>
        /// Permission defining whether this item can be enchanted or not.
        /// Default: true
        /// </summary>
        [XmlElement("no_enchant")]
        public XmlBoolean _noEnchant = XmlBoolean.TRUE;
        [XmlIgnore]
        public bool NoEnchant { get => (byte)_noEnchant == 1; }

        /// <summary>
        /// Permission defining whether this item can proc an enchant.
        /// Default: false
        /// </summary>
        [XmlElement("can_proc_enchant")]
        public XmlBoolean _canProcEnchant = XmlBoolean.FALSE;
        [XmlIgnore]
        public bool CanProcEnchant { get => (byte)_canProcEnchant == 1; }

        /// <summary>
        /// Permission defining whether this item can be fusioned with another.
        /// Default: false
        /// </summary>
        [XmlElement("can_composite_weapon")]
        public XmlBoolean _canCompositeWeapon = XmlBoolean.FALSE;
        [XmlIgnore]
        public bool CanCompositeWeapon { get => (byte)_canCompositeWeapon == 1; }

        /// <summary>
        /// Permission defining whether this item can be splitted once fusioned.
        /// Default: false
        /// </summary>
        [XmlElement("can_split")]
        public XmlBoolean _canSplit = XmlBoolean.FALSE;
        [XmlIgnore]
        public bool CanSplit { get => (byte)_canSplit == 1; }

        /// <summary>
        /// Permission defining whether this item can be deleted from inventory.
        /// Default: false
        /// </summary>
        [XmlElement("item_drop_permitted")]
        public XmlBoolean _dropPermitted = XmlBoolean.TRUE;
        [XmlIgnore]
        public bool DropPermitted { get => (byte)_dropPermitted == 1; }

        /// <summary>
        /// Races allowed to use this item.
        /// Default: string("pc_light pc_dark") both races.
        /// </summary>
        [XmlElement("race_permitted")]
        public string RacePermitted = "pc_light pc_dark";
        /// <summary>
        /// Undefined.
        /// </summary>
        [XmlElement("cannot_extraction")]
        public XmlBoolean _cannotExtract = XmlBoolean.TRUE;
        [XmlIgnore]
        public bool CannotExtract { get => (byte)_cannotExtract == 1; }

        [XmlElement("cannot_matter_option")]
        public XmlBoolean _cannotMatterOption = XmlBoolean.TRUE;
        [XmlIgnore]
        public bool CannotMatterOption { get => (byte)_cannotMatterOption == 1; }

        [XmlElement("cannot_matter_enchant")]
        public XmlBoolean _cannotMatterEnchant = XmlBoolean.FALSE;
        [XmlIgnore]
        public bool CannotMatterEnchant { get => (byte)_cannotMatterEnchant == 1; }

        /// <summary>
        /// Permission defining whether this item can be dyed.
        /// Default: false
        /// </summary>
        [XmlElement("can_dye")]
        public bool CanDye = false;

        /// <summary>
        /// Whether this item is a bundle of other items.
        /// Default: 0 (not a bundle).
        /// </summary>
        [XmlElement("disassembly_item")]
        public byte DisassemblyItem;
        [XmlElement("disassembly_type")]
        public byte DisassemblyType;

        [XmlElement("assembly_item")]
        public string AssemblyItem;
        /// <summary>
        /// Combine Skill to use for this item.
        /// Default: null (not usable for transmutation)
        /// </summary>
        [XmlElement("combineskill")]
        public string CombineSkill;
        /// <summary>
        /// undefined.
        /// </summary>
        [XmlElement("breakdown")]
        public bool Breakdown;
        [XmlElement("ride_usable")]
        public bool RideUsable = false;

        [XmlElement("default_prohibit")]
        public XmlBoolean _defaultProhibit = XmlBoolean.FALSE;
        [XmlIgnore]
        public bool DefaultProhibit { get => (byte)_defaultProhibit == 1; }

        /// <summary>
        /// Whether this quest item should drop for all members of a group, or only one.
        /// </summary>
        [XmlElement("drop_each_member")]
        public XmlBoolean _dropEachMember = XmlBoolean.TRUE;
        [XmlIgnore]
        public bool DropEachMember { get => (byte)_dropEachMember == 1; }

        [XmlElement("exceed_enchant")]
        public XmlBoolean _exceedEnchant = XmlBoolean.FALSE;
        [XmlIgnore]
        public bool ExceedEnchant { get => (byte)_exceedEnchant == 1; }

        [XmlElement("can_ap_extraction")]
        public XmlBoolean _canApExtraction = XmlBoolean.FALSE;
        [XmlIgnore]
        public bool CanApExtraction { get => (byte)_canApExtraction == 1; }

        [XmlElement("can_change_permanent")]
        public XmlBoolean _canChangePermanent = XmlBoolean.FALSE;
        [XmlIgnore]
        public bool CanChangePermanent { get => (byte)_canChangePermanent == 1; }

        [XmlElement("no_care_destroy")]
        public XmlBoolean _noCareDestroy = XmlBoolean.FALSE;
        [XmlIgnore]
        public bool NoCareDestroy { get => (byte)_noCareDestroy == 1; }

        [XmlElement("can_polish")]
        public XmlBoolean _canPolish = XmlBoolean.FALSE;
        [XmlIgnore]
        public bool CanPolish { get => (byte)_canPolish == 1; }
        [XmlElement("polish_burn_on_attack")]
        public short PolishBurnOnAttack;
        [XmlElement("polish_burn_on_defend")]
        public short PolishBurnOnDefend;
        [XmlElement("polish_set_name")]
        public string PolishSetName;

        [XmlElement("disuse_item")]
        public XmlBoolean _disuseItem = XmlBoolean.FALSE;
        [XmlIgnore]
        public bool DisuseItem { get => (byte)_disuseItem == 1; }
        [XmlElement("disuse_item_master_rate")]
        public short DisuseItemMasterRate;
        /// <summary>
        /// 0 = false, 1 = true
        /// </summary>
        [XmlElement("cannot_changeskin")]
        public bool CannotChangeskin;
        /// <summary>
        /// 0 = false, 1 = true
        /// </summary>
        [XmlElement("oversea_only")]
        public bool OverseaOnly;
        /// <summary>
        /// 0-1-2 type
        /// </summary>
        [XmlElement("cash_item")]
        public byte CashItem;
        /// <summary>
        /// 0-1-2 type
        /// </summary>
        [XmlElement("enchant_type")]
        public byte EnchantType;
        [XmlElement("enchant_name")]
        public string EnchantName;
        [XmlElement("enchant_cpstone")]
        public string EnchantCpstone;

        /// <summary>
        /// 0-1-2 type
        /// </summary>
        [XmlElement("authorize_type")]
        public byte AuthorizeType;
        [XmlElement("max_authorize")]
        public byte MaxAuthorize;
        [XmlElement("authorize_name")]
        public string AuthorizeName;
        [XmlElement("authorize_condition")]
        public byte AuthorizeCondition;
        [XmlElement("authorize_reset_type")]
        public byte AuthorizeResetType;

        [XmlElement("charge_way")]
        public byte ChargeWay;

        //[XmlElement("data")]
        //public Data Data;

        [XmlElement("robot_name")]
        public string RobotName;

        [XmlElement("housing_change_size")]
        public string HousingChangeSize;

        // Base Stats
        [XmlElement("str")]
        public short Strength;
        [XmlElement("agi")]
        public short Agility;
        [XmlElement("kno")]
        public short Knowledge;
        [XmlElement("hit_accuracy")]
        public short PhysicalAccuracy;
        [XmlElement("critical")]
        public short PhysicalCritical;
        [XmlElement("parry")]
        public short Parry;
        [XmlElement("magical_skill_boost")]
        public short MagicalSkillBoost;
        [XmlElement("magical_hit_accuracy")]
        public short MagicalAccuracy;
        [XmlElement("magical_skill_boost_resist")]
        public short MagicalSkillBoostResist;
        [XmlElement("dodge")]
        public short Dodge;
        [XmlElement("magical_resist")]
        public short MagicalResist;
        [XmlElement("physical_defend")]
        public short PhysicalDefend;
        [XmlElement("magical_defend")]
        public short MagicalDefend;
        [XmlElement("max_hp")]
        public short MaxHp;
        [XmlElement("block")]
        public short Block;
        [XmlElement("damage_reduce")]
        public short DamageReduce;
        [XmlElement("reduce_max")]
        public short ReduceMax;
        [XmlElement("physical_critical_reduce_rate")]
        public short PhysicalCriticalReduceRate;

        [XmlElement("gathering_point")]
        public short GatheringPoints;

        [XmlElement("extra_inventory")]
        public byte ExtraInventory;

        [XmlElement("stigma_type")]
        public StigmaType StigmaType;
        [XmlElement("require_shard")]
        public short StigmaRequiredShards;

        [XmlElement("option_slot_bonus")]
        public byte OptionSlotBonus;
        [XmlElement("bonus_apply")]
        public BonusApplyCondition BonusApplyCondition;

        [XmlElement("craft_recipe_info")]
        public string CraftRecipe;
        [XmlElement("sub_enchant_material_many")]
        public ushort SubEnchantMaterialMany;
        [XmlElement("sub_enchant_material_effect_type")]
        public SubEnchantMaterialEffectType SubEnchantMaterialEffectType;
        [XmlElement("sub_enchant_material_effect")]
        public ushort SubEnchantMaterialEffect;
        [XmlElement("package_permitted")]
        public byte PackagePermitted;

        [XmlElement("activation_skill")]
        public string ActivationSkill;
        [XmlElement("activation_level")]
        public byte ActivationSkillLevel;

        [XmlElement("disposable_trade_item")]
        public string DisposableTradeItem;
        [XmlElement("disposable_trade_item_count")]
        public byte DisposableTradeItemCount;

        [XmlElement("limit_attribute1")]
        public string LimitAttribute1;
        [XmlElement("limit_attribute_value1")]
        public byte LimitAttributeValue1;
        [XmlElement("limit_attribute2")]
        public string LimitAttribute2;
        [XmlElement("limit_attribute_value2")]
        public byte LimitAttributeValue2;
        [XmlElement("limit_attribute_desc")]
        public string LimitAttributeDesc;

        [XmlElement("highreform_input_groupset")]
        public byte HighreFormInputGroupset;
        [XmlElement("highreform_output_groupset")]
        public byte HighreFormOutputGroupset;

        [XmlElement("enchant_skill_set_name")]
        public string EnchantSkillSetName;
        [XmlElement("basic_skill_set_name")]
        public string BasicSkillSetName;

        [XmlElement("random_option_set")]
        public string RandomOptionSet;
        [XmlElement("reidentify_count")]
        public byte ReidentifyCount;
        [XmlElement("reidentify_type")]
        public byte ReidentifyType;
        [XmlElement("reidentify_count_not_decrease")]
        public bool ReidentifyCountNotDecrease;

        [XmlElement("can_pack_count")]
        public byte CanPackCount;

        [XmlElement("tooltip_type")]
        public byte TooltipType;

        [XmlElement("usable_rank_min")]
        public byte UsableRankMin;
        [XmlElement("usable_rank_max")]
        public byte UsableRankMax;
        [XmlElement("purchable_rank_min")]
        public byte PurchableRankMin;

        [XmlElement("trade_in_price")]
        public long TradeInPrice;

        [XmlElement("trade_in_abyss_point")]
        public long TradeInAbyssPoint;

        [XmlElement("skill_enchant_set_name")]
        public string SkillEnchantSetName;

        [XmlElement("skin_skill")]
        public string SkinSkill;

        [XmlElement("equiplevel_adj_bonus_min")]
        public byte EquipLevelAdjBonusMin;
        [XmlElement("equiplevel_adj_bonus_max")]
        public byte EquipLevelAdjBonusMax;
        [XmlElement("equiplevel_adj_bonus_prob")]
        public short EquipLevelAdjBonusProb;
        [XmlElement("equiplevel_adj_bonus_prob_rivision")]
        public byte EquipLevelAdjBonusProbEivision;

        [XmlElement("exclusive_attribute1")]
        public string ExclusiveAttribute1;
        [XmlElement("exclusive_attribute2")]
        public string ExclusiveAttribute2;
        [XmlElement("exclusive_attribute3")]
        public string ExclusiveAttribute3;
        [XmlElement("exclusive_attribute4")]
        public string ExclusiveAttribute4;
        [XmlElement("exclusive_attribute_desc")]
        public string ExclusiveAttributeDesc;

        [XmlElement("boost_str_desc")]
        public string BoostStrDesc;
        [XmlElement("boost_material")]
        public string BoostMaterial;
        [XmlElement("boost_material_num")]
        public short BoostMaterialNum;

        [XmlElement("target_item_category")]
        public string TargetItemCategory;
        [XmlElement("ap_extraction_rate")]
        public short ApExtractionRate;

        [XmlElement("custom_set_name")]
        public string CustomSetName;

        [XmlElement("doping_pet_useable")]
        public byte DopingPetUsable;

        [XmlElement("stat_enchant_type")]
        public string stat_enchant_type;
        [XmlIgnore]
        public Stat StatEnchantType = Stat.None;
        [XmlElement("stat_enchant_value")]
        public ushort StatEnchantValue;

        [XmlElement("stat_enchant_type1")]
        public string stat_enchant_type1;
        [XmlIgnore]
        public Stat StatEnchantType1 = Stat.None;
        [XmlElement("stat_enchant_value1")]
        public ushort StatEnchantValue1;

        [XmlElement("stat_enchant_type2")]
        public string stat_enchant_type2;
        [XmlIgnore]
        public Stat StatEnchantType2 = Stat.None;
        [XmlElement("stat_enchant_value2")]
        public ushort StatEnchantValue2;

        [XmlElement("stat_enchant_type3")]
        public string stat_enchant_type3;
        [XmlIgnore]
        public Stat StatEnchantType3 = Stat.None;
        [XmlElement("stat_enchant_value3")]
        public ushort StatEnchantValue3;

        [XmlElement("stat_enchant_type4")]
        public string stat_enchant_type4;
        [XmlIgnore]
        public Stat StatEnchantType4 = Stat.None;
        [XmlElement("stat_enchant_value4")]
        public ushort StatEnchantValue4;

        [XmlElement("stat_enchant_type5")]
        public string stat_enchant_type5;
        [XmlIgnore]
        public Stat StatEnchantType5 = Stat.None;
        [XmlElement("stat_enchant_value5")]
        public ushort StatEnchantValue5;

        [XmlElement("proc_enchant_skill")]
        public string ProcEnchantSkill;
        [XmlElement("proc_enchant_skill_level")]
        public byte ProcEnchantSkillLevel;
        [XmlElement("proc_enchant_break_prob")]
        public int ProcEnchantBreakProb;
        [XmlElement("proc_enchant_non_break_count")]
        public short ProcEnchantNonBreakCount;
        [XmlElement("proc_enchant_effect_occur_prob")]
        public ushort ProcEnchantEffectOccurProb;
        [XmlElement("proc_enchant_effect_occur_left_prob")]
        public ushort ProcEnchantEffectOccurLeftProb;
        [XmlElement("desc_proc")]
        public string ProcEnchantDescription;
        [XmlElement("option_slot_value")]
        public byte OptionSlotValue;
        [XmlElement("max_enchant_value")]
        public byte MaxEnchantValue;
        [XmlElement("max_enchant_bonus")]
        public byte MaxEnchantBonus;

        [XmlElement("bonus_addexp_item")]
        public string _bonusAddExpItem;
        [XmlIgnore]
        public StatEntry BonusAddExpItem = null;

        // Actions
        /// <summary>
        /// The conditioning level to be applied to the weapon on which this item is used.
        /// Default: 0 (Not a conditioning item)
        /// </summary>
        [XmlElement("charge_capacity")]
        public byte ChargeCapacity;
        /// <summary>
        /// The boost to apply to Physical and Magical attack for Power Shards.
        /// Default: 0 (No boost)
        /// </summary>
        [XmlElement("weapon_boost_value")]
        public byte WeaponBoostValue;
        /// <summary>
        /// The color to dye an item into using this dye.
        /// Default: null (Not a dying item)
        /// </summary>
        [XmlElement("dyeing_color")]
        public string DyeColor;
        /// <summary>
        /// The skill to teach the character when using this skill scroll.
        /// Default: null (Not a skill scroll)
        /// </summary>
        [XmlElement("skill_to_learn")]
        public string SkillToLearn;
        /// <summary>
        /// The emote to add to the character using this cash card.
        /// Default: 0 (Not an emote card)
        /// </summary>
        [XmlElement("cash_social")] // add emote
        public byte CashSocial;
        /// <summary>
        /// The title to add to the character using this card card.
        /// Default: 0 (Not a title card)
        /// </summary>
        [XmlElement("cash_title")]
        public short CashTitle;
        /// <summary>
        /// The levels to add to character warehouse when using this WH extend card.
        /// Default: 0 (Not a WH card)
        /// </summary>
        [XmlElement("inven_warehouse_max_extendlevel")]
        public byte WarehouseExtendLevel;
        /// <summary>
        /// The cosmetic preset to apply to the character using this cosmetic card.
        /// Default: null (Not a cosmetic card)
        /// </summary>
        [XmlElement("cosmetic_name")]
        public string CosmeticName;
        /// <summary>
        /// Still undetermined.
        /// </summary>
        [XmlElement("coupon_item")]
        public string CouponItem;
        /// <summary>
        /// Still undetermined.
        /// </summary>
        [XmlElement("coupon_item_count")]
        public ushort CouponItemCount;
        /// <summary>
        /// The name of the housing object to create when using this item.
        /// Default: null (Not a housing item)
        /// </summary>
        [XmlElement("summon_housing_object")]
        public string SummonHousingObject;
        /// <summary>
        /// The name of kisk to spawn.
        /// Default: null (Not a kisk)
        /// </summary>
        [XmlElement("toy_pet_name")]
        public string KiskName;
        /// <summary>
        /// The name of toypet to create from this egg.
        /// Default: null (Not a toypet egg)
        /// </summary>
        [XmlElement("func_pet_name")]
        public string ToyPetName;
        /// <summary>
        /// Specifies a limited time for using this toypet.
        /// Default: 0 (no limit time)
        /// </summary>
        [XmlElement("func_pet_dur_minute")]
        public int ToyPetDuration;
        [XmlElement("func_familiar_contract_name")]
        public string FuncFamiliarContractName;

        // Motion-related
        [XmlElement("custom_idle_anim")]
        public string CustomAnimation_Idle;
        [XmlElement("custom_run_anim")]
        public string CustomAnimation_Run;
        [XmlElement("custom_jump_anim")]
        public string CustomAnimation_Jump;
        [XmlElement("custom_rest_anim")]
        public string CustomAnimation_Rest;
        [XmlElement("custom_shop_anim")]
        public string CustomShopAnim;
        [XmlElement("anim_expire_time")]
        public int CustomAnimationExpireTime;

        /// <summary>
        /// The name of instance to reset cooldown of.
        /// Default: null (not an instance reset scroll)
        /// </summary>
        [XmlElement("reset_instance_coolt_sync_id")]
        public string ResetInstanceCooltSyncId;
        [XmlElement("recovery_instance_count")]
        public byte RecoveryInstanceCount;

        // 2.7 stuff
        public string f2p_pack_name;
        public int f2p_pack_available;
        public byte trial_user_can_vendor_buy;

        public ushort Mask;

        public int NameID;

        /// <summary>
        /// Item Stat Modifiers
        /// </summary>
        [XmlIgnore]
        public List<KeyValuePair<Stat, StatEntry>> Modifiers = new List<KeyValuePair<Stat, StatEntry>>();

        [XmlIgnore]
        public Dictionary<PlayerCharacterClass, byte> CharLevelMin = new Dictionary<PlayerCharacterClass, byte>();
        [XmlIgnore]
        public Dictionary<PlayerCharacterClass, byte> CharLevelMax = new Dictionary<PlayerCharacterClass, byte>();
        /// <summary>
        /// Those skills (name/minlevel) are required in order to enable this Stigma Stone.
        /// Default: Count == 0 which means no required skill.
        /// </summary>
        [XmlIgnore]
        public Dictionary<string, byte> StigmaRequiredSkills = new Dictionary<string, byte>();
        /// <summary>
        /// Those skills (name/level) will be added to character when socketing this Stigma Stone.
        /// Default: Count == 0 which means not a Stigma Stone.
        /// </summary>
        [XmlIgnore]
        public Dictionary<string, byte> StigmaGainedSkills = new Dictionary<string, byte>();

        /// <summary>
        /// List of unhandled XML Elements
        /// </summary>
        [XmlAnyElement]
        public List<XmlElement> OtherElements;

        protected override string[] GetRejectedElements()
        {
            return RejectedElements;
        }

        protected override List<XmlElement> GetOtherElements()
        {
            return OtherElements;
        }

        public int[] GetAcceptableCharLevels(PlayerCharacterClass clazz)
        {
            int[] result = new int[] { 1, 55 };
            if (CharLevelMin.ContainsKey(clazz))
                result[0] = CharLevelMin[clazz];
            if (CharLevelMax.ContainsKey(clazz))
                result[1] = CharLevelMax[clazz];
            return result;
        }

        public override void PostDeserialize()
        {
            base.PostDeserialize();

            // Normalize strings ids
            Name = Normalize(Name);
            Description = Normalize(Description);
            DescriptionEx = Normalize(DescriptionEx);
            DescriptionCraftman = Normalize(DescriptionCraftman);
            AbyssItem = Normalize(AbyssItem);
            ExtraCurrencyItem = Normalize(ExtraCurrencyItem);
            AreaToUse = Normalize(AreaToUse);
            OwnershipWorld = Normalize(OwnershipWorld);
            ReturnAlias = Normalize(ReturnAlias);
            ReturnWorldID = Normalize(ReturnWorldID);
            ActivationSkill = Normalize(ActivationSkill);
            CraftRecipe = Normalize(CraftRecipe);
            ProcEnchantSkill = Normalize(ProcEnchantSkill);
            ProcEnchantDescription = Normalize(ProcEnchantDescription);
            SkillToLearn = Normalize(SkillToLearn);
            CosmeticName = Normalize(CosmeticName);
            CouponItem = Normalize(CouponItem);
            SummonHousingObject = Normalize(SummonHousingObject);
            ToyPetName = Normalize(ToyPetName);
            KiskName = Normalize(KiskName);
            CustomAnimation_Idle = Normalize(CustomAnimation_Idle);
            CustomAnimation_Jump = Normalize(CustomAnimation_Jump);
            CustomAnimation_Rest = Normalize(CustomAnimation_Rest);
            CustomAnimation_Run = Normalize(CustomAnimation_Run);
            CustomShopAnim = Normalize(CustomShopAnim);
            ResetInstanceCooltSyncId = Normalize(ResetInstanceCooltSyncId);

            // Generate Name ID
            if (Description != null && DataManager.StringsByName.ContainsKey(Description))
            {
                NameID = DataManager.StringsByName[Description].Id;
            }
            else
            {
                Console.WriteLine($"{ID} Not found desc by name: {Description} or Description is Null");
            }

            //// StatEnchantType
            //if (stat_enchant_type != null)
            //{
            //    StatEnchantType = (Stat)Enum.Parse(typeof(Stat), stat_enchant_type, true);
            //    stat_enchant_type = "";
            //}
            //// StatEnchantType1
            //if (stat_enchant_type1 != null)
            //{
            //    StatEnchantType1 = (Stat)Enum.Parse(typeof(Stat), stat_enchant_type1, true);
            //    stat_enchant_type1 = "";
            //}
            //// StatEnchantType2
            //if (stat_enchant_type2 != null)
            //{
            //    StatEnchantType2 = (Stat)Enum.Parse(typeof(Stat), stat_enchant_type2, true);
            //    stat_enchant_type2 = "";
            //}
            //// StatEnchantType3
            //if (stat_enchant_type3 != null)
            //{
            //    StatEnchantType3 = (Stat)Enum.Parse(typeof(Stat), stat_enchant_type3, true);
            //    stat_enchant_type3 = "";
            //}
            //// StatEnchantType4
            //if (stat_enchant_type4 != null)
            //{
            //    StatEnchantType4 = (Stat)Enum.Parse(typeof(Stat), stat_enchant_type4, true);
            //    stat_enchant_type4 = "";
            //}
            //// StatEnchantType5
            //if (stat_enchant_type5 != null)
            //{
            //    StatEnchantType5 = (Stat)Enum.Parse(typeof(Stat), stat_enchant_type5, true);
            //    stat_enchant_type5 = "";
            //}

            // Generate mask
            Mask = 0;
            if (Lore)
                Mask |= (int)ItemPermission.Lore;
            if (CanExchange)
                Mask |= (int)ItemPermission.CanExchange;
            if (CanSellToNpc)
                Mask |= (int)ItemPermission.CanSellToNpc;
            if (CanStoreCharWH)
                Mask |= (int)ItemPermission.CanStoreCharWH;
            if (CanStoreAccountWH)
                Mask |= (int)ItemPermission.CanStoreAccountWH;
            if (CanStoreGuildWH)
                Mask |= (int)ItemPermission.CanStoreLegionWH;
            if (Breakable)
                Mask |= (int)ItemPermission.Breakable;
            if (SoulBindRequired)
                Mask |= (int)ItemPermission.SoulBindRequired;
            if (RemoveWhenLogout)
                Mask |= (int)ItemPermission.RemoveWhenLogout;
            if (!NoEnchant)
                Mask |= (int)ItemPermission.CanEnchant;
            if (CanProcEnchant)
                Mask |= (int)ItemPermission.CanProcEnchant;
            if (CanCompositeWeapon)
                Mask |= (int)ItemPermission.CanCompositeWeapon;
            if (!CannotChangeskin)
                Mask |= (int)ItemPermission.CanChangeSkin;
            if (CanSplit)
                Mask |= (int)ItemPermission.CanSplitWeapon;
            if (DropPermitted)
                Mask |= (int)ItemPermission.Deletable;
            if (CanDye)
                Mask |= (int)ItemPermission.CanDye;
            

            // Process modifiers
            List<XmlElement> bonusAttributes = OtherElements.FindAll(el => el.Name.StartsWith("bonus_attr"));
            foreach (XmlElement bonus_attr in bonusAttributes)
            {
                string[] bonus_data = bonus_attr.InnerText.Replace("  ", " ").Split(' ');
                Stat stat;
                Enum.TryParse<Stat>(bonus_data[0], true, out stat);
                if(stat == Stat.None)
                {
                    stat = StatConverter.GetStat(bonus_data[0]);
                }
                bool percent = false;
                int value;
                if(bonus_data.Length > 1)
                {
                    if (bonus_data[1].Contains('%'))
                    {
                        value = int.Parse(bonus_data[1].Replace("%", ""));
                        percent = true;
                    }
                    else
                        int.TryParse(bonus_data[1], out value);

                    Modifiers.Add(new KeyValuePair<Stat, StatEntry>(stat, new StatEntry(value, percent)));

                    OtherElements.Remove(bonus_attr);
                }
                else
                {
                    Debug.WriteLine($"Unknow bonus attr: \'{bonus_attr.InnerText}\'");
                }
            }
            ///TODO
            //if (Strength > 0)
            //    Modifiers.Add(new KeyValuePair<Stat, StatEntry>(Stat.phyAttack, new StatEntry(Strength, false)));
            //if (Agility > 0)
            //    Modifiers.Add(new KeyValuePair<Stat, StatEntry>(Stat.agidex, new StatEntry(Agility, false)));
            //if (Knowledge > 0)
            //    Modifiers.Add(new KeyValuePair<Stat, StatEntry>(Stat.kno, new StatEntry(Knowledge, false)));
            //if (PhysicalDefend > 0)
            //    Modifiers.Add(new KeyValuePair<Stat, StatEntry>(Stat.physicalDefend, new StatEntry(PhysicalDefend, false)));
            //if (PhysicalAccuracy > 0)
            //    Modifiers.Add(new KeyValuePair<Stat, StatEntry>(Stat.hitAccuracy, new StatEntry(PhysicalAccuracy, false)));
            //if (PhysicalCritical > 0)
            //    Modifiers.Add(new KeyValuePair<Stat, StatEntry>(Stat.critical, new StatEntry(PhysicalCritical, false)));
            //if (Parry > 0)
            //    Modifiers.Add(new KeyValuePair<Stat, StatEntry>(Stat.parry, new StatEntry(Parry, false)));
            //if (MagicalSkillBoost > 0)
            //    Modifiers.Add(new KeyValuePair<Stat, StatEntry>(Stat.MagicalSkillBoost, new StatEntry(MagicalSkillBoost, false)));
            //if (MagicalAccuracy > 0)
            //    Modifiers.Add(new KeyValuePair<Stat, StatEntry>(Stat.MagicalHItAccuracy, new StatEntry(MagicalAccuracy, false)));
            //if (Dodge > 0)
            //    Modifiers.Add(new KeyValuePair<Stat, StatEntry>(Stat.dodge, new StatEntry(Dodge, false)));
            //if (MagicalResist > 0)
            //    Modifiers.Add(new KeyValuePair<Stat, StatEntry>(Stat.magicalResist, new StatEntry(MagicalResist, false)));
            //if (Block > 0)
            //    Modifiers.Add(new KeyValuePair<Stat, StatEntry>(Stat.block, new StatEntry(Block, false)));
            //if (DamageReduce > 0)
            //    Modifiers.Add(new KeyValuePair<Stat, StatEntry>(Stat.HiddenBlockPenetration, new StatEntry(DamageReduce, false)));
            //if (_bonusAddExpItem != null)
            //{
            //    string[] bonus_data = _bonusAddExpItem.Replace("  ", " ").Split(' ');
            //    Stat stat = (Stat)Enum.Parse(typeof(Stat), bonus_data[0], true);

            //    bool percent = false;
            //    int value;
            //    if (bonus_data[1].Contains('%'))
            //    {
            //        value = int.Parse(bonus_data[1].Replace("%", ""));
            //        percent = true;
            //    }
            //    else
            //        int.TryParse(bonus_data[1], out value);
            //    BonusAddExpItem = new StatEntry(value, percent);
            //}
            // Process class requirements
            foreach (XmlElement class_req_attr in OtherElements.FindAll(el =>
            {
                PlayerCharacterClass result;
                Enum.TryParse(el.Name.Replace("_max", ""), true, out result);
                return result != PlayerCharacterClass.None && result != default;
            }))
            {
                bool max = class_req_attr.Name.Contains("_max");
                byte value = byte.Parse(class_req_attr.InnerText);
                PlayerCharacterClass clazz = (PlayerCharacterClass)Enum.Parse(typeof(PlayerCharacterClass), class_req_attr.Name.Replace("_max", ""), true);
                if (max)
                    CharLevelMax.Add(clazz, value);
                else
                    CharLevelMin.Add(clazz, value);
                OtherElements.Remove(class_req_attr);
            }

            //// Process Stigma Required Skills
            //foreach (XmlElement stigma_req_sk in OtherElements.FindAll(el => el.Name.StartsWith("require_skill") && !el.Name.EndsWith("_lv")))
            //{
            //    string[] skills = stigma_req_sk.InnerText.Split(',');
            //    XmlElement lvlelem = OtherElements.Find(el => el.Name == stigma_req_sk.Name + "_lv");
            //    if (lvlelem == null)
            //    {
            //        Console.WriteLine("Stigma skill requirement without level, skipping !");
            //        continue;
            //    }
            //    foreach (string sk in skills)
            //    {
            //        StigmaRequiredSkills.Add(sk, byte.Parse(lvlelem.InnerText));
            //    }
            //    OtherElements.Remove(lvlelem);
            //    OtherElements.Remove(stigma_req_sk);
            //}

            //// Process Stigma Gained Skills
            //foreach (XmlElement stigma_g_sk in OtherElements.FindAll(el => el.Name.StartsWith("gain_skill")))
            //{
            //    XmlElement levelem = OtherElements.Find(el => el.Name == stigma_g_sk.Name.Replace("skill", "level"));
            //    if (levelem != null)
            //        StigmaGainedSkills.Add(stigma_g_sk.Name, byte.Parse(levelem.InnerText));
            //    else
            //        StigmaGainedSkills.Add(stigma_g_sk.Name, 1);
            //    OtherElements.Remove(levelem);
            //    OtherElements.Remove(stigma_g_sk);
            //}

            //// Print out other elements for debug
            //if (ConfigurationManager.AppSettings["DebugClientItems"].ToString() == "true")
            //{
            //    foreach (XmlElement elem in OtherElements)
            //    {
            //        Console.WriteLine("Unhandled Item Element in [" + ID + "] : '" + elem.Name + "' value = '" + elem.InnerText + "'");
            //        Console.ReadLine();
            //    }
            //    if (Data != null)
            //    {
            //        if (Data.Datas.Count > 0)
            //        {
            //            foreach (var item in Data.Datas)
            //            {
            //                foreach (var other in item.OtherElements)
            //                {
            //                    Console.WriteLine("Unhandled Data Item Element in [" + ID + "] : '" + other.Name + "' value = '" + other.InnerText + "'" + "  Data Count: " + Data.Datas.Count);
            //                    Console.ReadLine();
            //                }
            //            }
            //        }
            //    }
            //}
        }
        public bool IsTwoHandWeapon
        {
            get
            {
                if (WeaponType != WeaponType.NoWeapon)
                {
                    switch (WeaponType)
                    {
                        case WeaponType.Book:
                        case WeaponType.Orb:
                        case WeaponType.Polearm:
                        case WeaponType.Staff:
                        case WeaponType.Sword2H:
                        case WeaponType.Toolpick:
                        case WeaponType.Toolrod:
                        case WeaponType.Bow:
                        case WeaponType.Cannon:
                        case WeaponType.Harp:
                        case WeaponType.KeyBlade:
                            return true;
                        default:
                            return false;
                    }
                }
                return false;
            }
        }
        public bool IsShield => ArmorType == ArmorType.NoArmor && EquipmentSlot == EquipmentSlot.SubHand;
    }
}
