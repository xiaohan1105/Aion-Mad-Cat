using Common.Models;
using Common.Models.Colors;
using Common.Models.Enums;
using Common.Utilities;
using GameWorldServer.Data;
using GameWorldServer.Data.Templates.Models;
using GameWorldServer.Model.AionObject.Enums;
using GameWorldServer.Model.AionObject.Items.Actions;
using GameWorldServer.Model.AionObject.Items.Enums;
using GameWorldServer.Model.AionObject.Items.Services;
using GameWorldServer.Model.AionObject.Items.Templates.Enchantment;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Familiars.Templates;
using GameWorldServer.Model.AionObject.VisibleObjects.Rides.Templates;
using GameWorldServer.Model.Broker.Enums;
using GameWorldServer.Model.Rankings.Abyss.Enums;
using GameWorldServer.Model.Recipes.Templates;
using GameWorldServer.Model.Stats;
using GameWorldServer.Model.Stats.Enums;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Serialization;

namespace GameWorldServer.Model.AionObject.Items.Templates
{
    public class ItemTemplate : ITemplate
    {
        [XmlElement("id")]
        public int Id { get; set; }
        [XmlElement("name")]
        public string Name { get; set; }
        [XmlElement("desc")]
        public string Desc;
        [XmlIgnore]
        public ClientStringTemplate Description;
        [XmlElement("weapon_type")]
        public WeaponType WeaponType = WeaponType.NoWeapon;
        [XmlElement("armor_type")]
        public ArmorType ArmorType = ArmorType.None;
        [XmlElement("attack_type")]
        public AttackType AttackType = AttackType.Physical;
        [XmlElement("bonus_apply")]
        public BonusApply BonusApply = BonusApply.None;
        [XmlElement("item_type")]
        public ItemType ItemType = ItemType.Normal;
        [XmlElement("quality")]
        public QualityType Quality;
        [XmlElement("equipment_slots")]
        public EquipmentSlot EquipmentSlots = EquipmentSlot.None;
        [XmlElement("material")]
        public string Material;
        [XmlElement("price")]
        public long Price;
        [XmlElement("luna_price")]
        public long LunaPrice;
        [XmlElement("max_stack_count")]
        public long MaxStackCount = 1;
        [XmlElement("min_damage")]
        public short MinDamage;
        [XmlElement("max_damage")]
        public short MaxDamage;
        [XmlElement("str")]
        public short Str;
        [XmlElement("agi")]
        public short Agi;
        [XmlElement("kno")]
        public short Kno;
        [XmlElement("hit_accuracy")]
        public short HitAccuracy;
        [XmlElement("critical")]
        public short Critical;
        [XmlElement("parry")]
        public short Parry;
        [XmlElement("magical_skill_boost")]
        public short MagicalSkillBoost;
        [XmlElement("magical_skill_boost_resist")]
        public short MagicalSkillBoostResist;
        [XmlElement("magical_hit_accuracy")]
        public short MagicalHitAccuracy;
        [XmlElement("attack_delay")]
        public short AttackDelay;
        [XmlElement("hit_count")]
        public byte HitCount;
        [XmlElement("attack_gap")]
        public string AttackGap;
        [XmlElement("attack_range")]
        public float AttackRange;
        [XmlElement("level")]
        public byte Level;
        [XmlElement("lore")]
        public bool Lore = true;
        [XmlElement("can_exchange")]
        public bool CanExchange = true;
        [XmlElement("can_sell_to_npc")]
        public bool CanSellToNpc = true;
        [XmlElement("can_deposit_to_character_warehouse")]
        public bool CanDepositToCharacterWarehouse = false;
        [XmlElement("can_deposit_to_account_warehouse")]
        public bool CanDepositToAccountWarehouse = true;
        [XmlElement("can_deposit_to_guild_warehouse")]
        public bool CanDepositToGuildWarehouse = true;
        [XmlElement("breakable")]
        public bool Breakable = false;
        [XmlElement("soul_bind")]
        public bool SoulBind = true;
        [XmlElement("remove_when_logout")]
        public bool RemoveWhenLogout = true;
        [XmlElement("can_exchange_only_guildmember")]
        public bool CanExchangeOnlyGuildmember = true;
        [XmlElement("gender_permitted")]
        public Gender GenderPermitted = Gender.All;
        [XmlElement("warrior")]
        public byte Warrior;
        [XmlElement("scout")]
        public byte Scout;
        [XmlElement("mage")]
        public byte Mage;
        [XmlElement("cleric")]
        public byte Cleric;
        [XmlElement("engineer")]
        public byte Engineer;
        [XmlElement("artist")]
        public byte Artist;
        [XmlElement("fighter")]
        public byte Fighter;
        [XmlElement("knight")]
        public byte Knight;
        [XmlElement("assassin")]
        public byte Assassin;
        [XmlElement("ranger")]
        public byte Ranger;
        [XmlElement("wizard")]
        public byte Wizard;
        [XmlElement("elementalist")]
        public byte Elementalist;
        [XmlElement("chanter")]
        public byte Chanter;
        [XmlElement("priest")]
        public byte Priest;
        [XmlElement("gunner")]
        public byte Gunner;
        [XmlElement("bard")]
        public byte Bard;
        [XmlElement("rider")]
        public byte Rider;
        [XmlElement("option_slot_value")]
        public byte OptionSlotValue;
        [XmlElement("special_slot_value")]
        public byte SpecialSlotValue;
        [XmlElement("option_slot_bonus")]
        public byte OptionSlotBonus;
        [XmlElement("no_enchant")]
        public bool NoEnchant;
        [XmlElement("max_enchant_value")]
        public byte? MaxEnchantValue;
        [XmlElement("can_proc_enchant")]
        public bool CanProcEnchant;
        [XmlElement("can_composite_weapon")]
        public bool CanCompositeWeapon;
        [XmlElement("cannot_changeskin")]
        public bool CannotChangeskin;
        [XmlElement("cash_item")]
        public byte CashItem;
        [XmlElement("can_split")]
        public bool CanSplit;
        [XmlElement("item_drop_permitted")]
        public bool ItemDropPermitted;
        [XmlElement("can_ap_extraction")]
        public bool CanApExtraction;
        [XmlElement("can_polish")]
        public bool CanPolish;
        [XmlElement("polish_burn_on_attack")]
        public short PolishBurnOnAttack;
        [XmlElement("polish_burn_on_defend")]
        public short PolishBurnOnDefend;
        [XmlElement("oversea_only")]
        public bool OverseaOnly = true;
        [XmlElement("race_permitted")]
        public string m_racePermitted;
        [XmlIgnore]
        public List<Race> RacePermitted;
        [XmlElement("exceed_enchant")]
        public bool ExceedEnchant = false;
        [XmlElement("basic_length")]
        public float BasicLength;
        [XmlElement("cannot_extraction")]
        public bool CannotExtraction = false;
        [XmlElement("bonus_attr1")]
        public string m_bonusAttr1;
        [XmlElement("bonus_attr2")]
        public string m_bonusAttr2;
        [XmlElement("bonus_attr3")]
        public string m_bonusAttr3;
        [XmlElement("enchant_skill_set_name")]
        public string EnchantSkillSetName;
        [XmlElement("bm_restrict_category")]
        public byte BmRestrictCategory;
        [XmlElement("disposable_trade_item")]
        public string DisposableTradeItem;
        [XmlElement("disposable_trade_item_count")]
        public int DisposableTradeItemCount;
        [XmlElement("custom_set_name")]
        public string CustomSetName;
        [XmlElement("temporary_exchange_time")]
        public int TemporaryExchangeTime;
        [XmlElement("can_pack_count")]
        public byte CanPackCount;
        [XmlElement("bonus_attr4")]
        public string m_bonusAttr4;
        [XmlElement("abyss_point")]
        public long AbyssPoint;
        [XmlElement("bonus_attr12")]
        public string m_bonusAttr12;
        [XmlElement("abyss_item")]
        public string AbyssItem;
        [XmlElement("abyss_item_count")]
        public int AbyssItemCount;
        [XmlElement("tooltip_type")]
        public byte TooltipType;
        [XmlElement("skin_skill")]
        public string SkinSkill;//AppearanceSkill
        [XmlElement("basic_skill_set_name")]
        public string BasicSkillSetName;//SKill template item skill type
        [XmlElement("enchant_type")]
        public byte EnchantType;
        [XmlElement("bonus_attr5")]
        public string m_bonusAttr5;
        [XmlElement("warrior_max")]
        public byte WarriorMax = byte.MaxValue;
        [XmlElement("scout_max")]
        public byte ScoutMax = byte.MaxValue;
        [XmlElement("mage_max")]
        public byte MageMax = byte.MaxValue;
        [XmlElement("cleric_max")]
        public byte ClericMax = byte.MaxValue;
        [XmlElement("engineer_max")]
        public byte EngineerMax = byte.MaxValue;
        [XmlElement("artist_max")]
        public byte ArtistMax = byte.MaxValue;
        [XmlElement("fighter_max")]
        public byte FighterMax = byte.MaxValue;
        [XmlElement("knight_max")]
        public byte KnightMax = byte.MaxValue;
        [XmlElement("assassin_max")]
        public byte AssassinMax = byte.MaxValue;
        [XmlElement("ranger_max")]
        public byte RangerMax = byte.MaxValue;
        [XmlElement("wizard_max")]
        public byte WizardMax = byte.MaxValue;
        [XmlElement("elementalist_max")]
        public byte ElementalistMax = byte.MaxValue;
        [XmlElement("chanter_max")]
        public byte ChanterMax = byte.MaxValue;
        [XmlElement("priest_max")]
        public byte PriestMax = byte.MaxValue;
        [XmlElement("gunner_max")]
        public byte GunnerMax = byte.MaxValue;
        [XmlElement("bard_max")]
        public byte BardMax = byte.MaxValue;
        [XmlElement("rider_max")]
        public byte RiderMax = byte.MaxValue;
        [XmlElement("max_enchant_bonus")]
        public byte MaxEnchantBonus;
        [XmlElement("extra_currency_item")]
        public string ExtraCurrencyItem;
        [XmlElement("extra_currency_item_count")]
        public int ExtraCurrencyItemCount;
        [XmlElement("bonus_attr6")]
        public string m_bonusAttr6;
        [XmlElement("bonus_attr7")]
        public string m_bonusAttr7;
        [XmlElement("bonus_attr8")]
        public string m_bonusAttr8;
        [XmlElement("extract_skin_type")]
        public byte ExtractSkinType;
        [XmlElement("confirm_to_delete_cash_item")]
        public bool ConfirmToDeleteCashItem;
        [XmlElement("cash_available_minute")]
        public int CashAvailableMinute = 0;
        [XmlElement("expire_time")]
        public int ExpireTime;
        [XmlElement("item_highdeva")]
        public bool ItemHighdeva = false;
        [XmlElement("charge_way")]
        public byte ChargeWay;
        [XmlElement("charge_level")]
        public byte ChargeLevel;
        [XmlElement("charge_price1")]
        public float ChargePrice1;
        [XmlElement("bonus_attr_a1")]
        public string m_bonusAttrA1;
        [XmlElement("bonus_attr_a2")]
        public string m_bonusAttrA2;
        [XmlElement("bonus_attr_a3")]
        public string m_bonusAttrA3;
        [XmlElement("bonus_attr_a4")]
        public string m_bonusAttrA4;
        [XmlElement("burn_on_attack")]
        public short BurnOnAttack;
        [XmlElement("burn_on_defend")]
        public short BurnOnDefend;
        [XmlElement("recommend_rank")]
        public AbyssRankType RecommendRank = AbyssRankType.SoldierRank9;
        [XmlElement("usable_rank_min")]
        public AbyssRankType UsableRankMin = AbyssRankType.SoldierRank9;
        [XmlElement("purchable_rank_min")]
        public AbyssRankType PurchableRankMin = AbyssRankType.SoldierRank9;
        [XmlElement("usable_rank_max")]
        public AbyssRankType UsableRankMax = AbyssRankType.ArmyGovernor;
        [XmlElement("charge_price2")]
        public float ChargePrice2;
        [XmlElement("bonus_attr_b1")]
        public string m_bonusAttrB1;
        [XmlElement("bonus_attr_b2")]
        public string m_bonusAttrB2;
        [XmlElement("bonus_attr_b3")]
        public string m_bonusAttrB3;
        [XmlElement("bonus_attr_b4")]
        public string m_bonusAttrB4;
        [XmlArray("trade_in_item_list")]
        [XmlArrayItem("data")]
        public TradeInItem[] TradeInItemList;
        [XmlElement("trade_in_price")]
        public long TradeInPrice;
        [XmlElement("trade_in_abyss_point")]
        public long TradeInAbyssPoint;
        [XmlElement("random_option_set")]
        public string RandomOptionSet;
        [XmlElement("reidentify_count")]
        public byte ReidentifyCount;
        [XmlElement("skill_enchant_set_name")]
        public string SkillEnchantSetName;
        [XmlElement("cannot_matter_option")]
        public bool CannotMatterOption;
        [XmlElement("bonus_attr9")]
        public string m_bonusAttr9;
        [XmlElement("enchant_name")]
        public string EnchantName;
        [XmlElement("bonus_attr10")]
        public string m_bonusAttr10;
        [XmlElement("max_authorize")]
        public byte? MaxAuthorize;
        [XmlElement("authorize_type")]
        public byte AuthorizeType;
        [XmlElement("authorize_name")]
        public string AuthorizeName;
        [XmlElement("can_change_permanent")]
        public bool CanChangePermanent;
        [XmlElement("bonus_attr11")]
        public string m_bonusAttr11;
        [XmlElement("disuse_item")]
        public bool DisuseItem;
        [XmlElement("disuse_item_master_rate")]
        public short DisuseItemMasterRate;
        [XmlElement("robot_name")]
        public string RobotName;
        [XmlElement("magical_resist")]
        public short MagicalResist;
        [XmlElement("magical_defend")]
        public short MagicalDefend;
        [XmlElement("physical_defend")]
        public short PhysicalDefend;
        [XmlElement("block")]
        public short Block;
        [XmlElement("dodge")]
        public short Dodge;
        [XmlElement("authorize_condition")]
        public byte AuthorizeCondition;
        [XmlElement("parts_slot_bonus_value")]
        public byte PartsSlotBonusValue;
        [XmlElement("parts_slot_type")]
        public byte PartsSlotType;
        [XmlElement("parts_slot_value")]
        public byte PartsSlotValue;
        [XmlElement("extra_inventory")]
        public byte ExtraInventory = 1;
        [XmlElement("quest")]
        public byte Quest;
        [XmlElement("quest_label")]
        public byte QuestLabel;
        [XmlElement("guild_level_permitted")]
        public byte GuildLevelPermitted;
        [XmlElement("gain_skill_group1")]
        public string GainSkillGroup1;
        [XmlElement("stigma_type")]
        public string StigmaType;
        [XmlElement("gain_skill_group2")]
        public string GainSkillGroup2;
        [XmlElement("tool_type")]
        public string ToolType;
        [XmlElement("combineskill")]
        public string CombineSkill;
        [XmlElement("category")]
        public string Category;
        [XmlElement("boost_material")]
        public string BoostMaterial;
        [XmlElement("boost_material_num")]
        public int BoostMaterialNum;
        [XmlElement("disassembly_item")]
        public bool DisassemblyItem;
        [XmlElement("activation_mode")]
        public string ActivationMode;
        [XmlElement("activation_count")]
        public short ActivationCount;
        [XmlElement("breakdown")]
        public bool Breakdown;
        [XmlElement("activate_target")]
        public string ActivateTarget;
        [XmlElement("use_delay_type_id")]
        public short UseDelayTypeId;
        [XmlElement("use_delay")]
        public int UseDelay;
        [XmlElement("casting_delay")]
        public short CastingDelay;
        [XmlElement("target_item_category")]
        public string TargetItemCategory;//TODO extraction
        [XmlElement("ap_extraction_rate")]
        public short ApExtractionRate;
        [XmlElement("sub_enchant_material_many")]
        public short SubEnchantMaterialMany;
        [XmlElement("package_permitted")]
        public byte PackagePermitted;
        [XmlElement("polish_set_name")]
        public string PolishSetName;
        [XmlElement("sub_enchant_material_effect_type")]
        public string SubEnchantMaterialEffectType;
        [XmlElement("sub_enchant_material_effect")]
        public short SubEnchantMaterialEffect;
        [XmlElement("target_item_level_min")]
        public byte TargetItemLevelMin;
        [XmlElement("target_item_level_max")]
        public byte TargetItemLevelMax = byte.MinValue;
        [XmlElement("reidentify_type")]
        public byte ReidentifyType;
        [XmlElement("reidentify_count_not_decrease")]
        public bool ReidentifyCountNotDecrease;
        [XmlElement("authorize_reset_type")]
        public bool AuthorizeResetType = true;//set 0 if break, or not TODO any
        [XmlElement("stat_enchant_type1")]
        public string StatEnchantType1;
        [XmlElement("stat_enchant_value1")]
        public short StatEnchantValue1;
        [XmlElement("stat_enchant_type2")]
        public string StatEnchantType2;
        [XmlElement("stat_enchant_value2")]
        public short StatEnchantValue2;
        [XmlElement("stat_enchant_type3")]
        public string StatEnchantType3;
        [XmlElement("stat_enchant_value3")]
        public short StatEnchantValue3;
        [XmlElement("stat_enchant_type4")]
        public string StatEnchantType4;
        [XmlElement("stat_enchant_value4")]
        public short StatEnchantValue4;
        [XmlElement("stat_enchant_type5")]
        public string StatEnchantType5;
        [XmlElement("stat_enchant_value5")]
        public short StatEnchantValue5;
        [XmlElement("target_parts_slot_type")]
        public byte TargetPartsSlotType;
        [XmlElement("proc_enchant_skill")]
        public string ProcEnchantSkill;
        [XmlElement("proc_enchant_skill_level")]
        public byte ProcEnchantSkillLevel;
        [XmlElement("proc_enchant_effect_occur_prob")]
        public short ProcEnchantEffectOccurProb;
        [XmlElement("proc_enchant_effect_occur_left_prob")]
        public short ProcEnchantEffectOccurLeftProb;
        [XmlElement("proc_enchant_break_prob")]
        public int ProcEnchantBreakProb;
        [XmlElement("proc_enchant_non_break_count")]
        public short ProcEnchantNonBreakCount;
        [XmlElement("charge_capacity")]
        public byte ChargeCapacity;
        [XmlElement("unit_sell_count")]
        public short UnitSellCount;
        [XmlElement("weapon_boost_value")]
        public short WeaponBoostValue;
        [XmlElement("dyeing_color")]
        public string DyeingColor;
        [XmlElement("skill_to_learn")]
        public string SkillToLearn;
        [XmlElement("summon_housing_object")]
        public string SummonHousingObject;
        [XmlElement("doc_bg")]
        public string DocBg;
        [XmlElement("custom_part_name")]
        public string CustomPartName;
        [XmlElement("area_to_use")]
        public string AreaToUse;
        [XmlElement("activation_skill")]
        public string ActivationSkill;
        [XmlElement("activation_level")]
        public byte ActivationLevel;
        [XmlElement("activate_target_race")]
        public string ActivateTargetRace;
        [XmlElement("drop_each_member")]
        public bool DropEachMember;
        [XmlElement("equip_type")]
        public bool EquipType = true;
        [XmlElement("difficulty")]
        public string Difficulty;
        [XmlElement("can_dye")]
        public bool CanDye = true;
        [XmlElement("use_emblem")]
        public bool UseEmblem = false;
        [XmlElement("booster_wing")]
        public bool BoosterWing = false;
        [XmlElement("func_pet_name")]
        public string FuncPetName;
        [XmlElement("func_pet_dur_minute")]
        public int FuncPetDurMinute;
        [XmlElement("default_color_m")]
        public string DefaultColorM;
        [XmlElement("default_color_f")]
        public string DefaultColorF;
        [XmlElement("damage_reduce")]
        public int DamageReduce;
        [XmlElement("reduce_max")]
        public int ReduceMax;
        [XmlElement("max_hp")]
        public int MaxHp;
        [XmlElement("physical_critical_reduce_rate")]
        public int PhysicalCriticalReduceRate;
        [XmlElement("equiplevel_adj_bonus_min")]
        public byte EquiplevelAdjBonusMin;
        [XmlElement("equiplevel_adj_bonus_max")]
        public byte EquiplevelAdjBonusMax;
        [XmlElement("equiplevel_adj_bonus_prob")]
        public short EquiplevelAdjBonusProb;
        [XmlElement("equiplevel_adj_bonus_prob_rivision")]
        public byte EquiplevelAdjBonusProbRivision;
        [XmlElement("exclusive_attribute1")]
        public string ExclusiveAttribute1;
        [XmlElement("exclusive_attribute2")]
        public string ExclusiveAttribute2;
        [XmlElement("exclusive_attribute3")]
        public string ExclusiveAttribute3;
        [XmlElement("exclusive_attribute4")]
        public string ExclusiveAttribute4;
        [XmlElement("highreform_input_groupset")]
        public byte HighreformInputGroupset;
        [XmlElement("highreform_output_groupset")]
        public byte HighreformOutputGroupset;
        [XmlElement("limit_attribute1")]
        public string LimitAttribute1;
        [XmlElement("limit_attribute_value1")]
        public byte LimitAttributeValue1;
        [XmlElement("limit_attribute2")]
        public string LimitAttribute2;
        [XmlElement("limit_attribute_value2")]
        public byte LimitAttributeValue2;
        [XmlElement("no_care_destroy")]
        public bool NoCareDestroy;
        [XmlElement("gathering_point")]
        public short GatheringPoint;
        [XmlElement("disassembly_type")]
        public DisassemblyType DisassemblyType;
        [XmlElement("craft_recipe_info")]
        public string m_craftRecipeInfo;
        [XmlIgnore]
        public CombineRecipeTemplate CraftRecipeInfo;
        [XmlElement("default_prohibit")]
        public bool DefaultProhibit = true;
        [XmlElement("doping_pet_useable")]
        public bool DopingPetUseable = false;
        [XmlElement("ownership_world")]
        public string OwnershipWorld;
        [XmlElement("ride_usable")]
        public bool RideUsable = false;
        [XmlElement("return_alias")]
        public string ReturnAlias;
        [XmlElement("return_worldid")]
        public int ReturnWorldid;
        [XmlElement("bonus_addexp_item")]
        public string m_bonusAddexpItem;
        [XmlElement("multi_return_item")]
        public string MultiReturnItem;
        [XmlElement("round_return_item")]
        public bool RoundReturnItem = false;
        [XmlElement("cash_social")]
        public byte CashSocial;
        [XmlElement("cash_title")]
        public short? CashTitle;
        [XmlElement("auto_use_on_mail_get_item")]
        public bool AutoUseOnMailGetItem = false;
        [XmlElement("inven_warehouse_max_extendlevel")]
        public byte InvenWarehouseMaxExtendlevel;
        [XmlElement("housing_change_size")]
        public string HousingChangeSize;
        [XmlElement("cosmetic_name")]
        public string CosmeticName;
        [XmlElement("coupon_item")]
        public string CouponItem;
        [XmlElement("coupon_item_count")]
        public int CouponItemCount;
        [XmlElement("toy_pet_name")]
        public string ToyPetName;
        [XmlElement("enchant_cpstone")]
        public string EnchantCpstone;
        [XmlElement("reset_instance_coolt_sync_id")]
        public string m_resetInstanceCooltSyncId;
        [XmlIgnore]
        public List<short> ResetInstanceCooltSyncId;
        [XmlElement("recovery_instance_count")]
        public byte RecoveryInstanceCount;
        [XmlElement("assembly_item")]
        public string AssemblyItem;
        [XmlElement("custom_idle_anim")]
        public string CustomIdleAnim;
        [XmlElement("custom_run_anim")]
        public string CustomRunAnim;
        [XmlElement("custom_jump_anim")]
        public string CustomJumpAnim;
        [XmlElement("custom_rest_anim")]
        public string CustomRestAnim;
        [XmlElement("anim_expire_time")]
        public int AnimExpireTime;
        [XmlElement("custom_shop_anim")]
        public string CustomShopAnim;
        [XmlElement("f2p_pack_name")]
        public string F2pPackName;
        [XmlElement("f2p_pack_available")]
        public int F2pPackAvailable;
        [XmlElement("trial_user_can_vendor_buy")]
        public bool TrialUserCanVendorBuy = false;
        [XmlElement("char_bm_name")]
        public string CharBmName;
        [XmlElement("char_bm_available_duration")]
        public int CharBmAvailableDuration;
        [XmlElement("char_bm_unique")]
        public short CharBmUnique;
        [XmlElement("exp_extraction_cost")]
        public string ExpExtractionCost;
        [XmlElement("exp_extraction_reward")]
        public string ExpExtractionReward;
        [XmlElement("gain_skill_costume1")]
        public string GainSkillCostume1;
        [XmlElement("gain_skill_costume2")]
        public string GainSkillCostume2;
        [XmlElement("ride_data_name")]
        public string RideDataName;
        [XmlElement("func_familiar_contract_name")]
        public string FuncFamiliarContractName;
        [XmlIgnore]
        public RideTemplate RideTemplate;
        [XmlIgnore]
        public RobotTemplate RobotTemplate;
        [XmlIgnore]
        public ushort Mask;
        [XmlIgnore]
        public AItemAction ItemAction;
        [XmlIgnore]
        protected IEnchantmentTable m_enchantmentTable;
        [XmlIgnore]
        protected EnchantCpstoneTemplate m_enchantCpstoneTemplate;
        [XmlIgnore]
        protected ExceedSkillSet m_enchantSkills;
        [XmlIgnore]
        protected EnchantSkillBoost m_enchantSkillBoost;
        [XmlIgnore]
        protected PolishBonusSetlist m_polishBonusSetlist;
        [XmlIgnore]
        protected ItemCustomSetTemplate m_customSet;
        [XmlIgnore]
        protected MultiReturnTemplate m_multiReturnTemplate;
        [XmlIgnore]
        protected FamiliarContract m_familiarContract;
        public short MeanDamage => (short)((MinDamage + MaxDamage) / 2);
        [XmlIgnore]
        public List<SimpleBonus> Bonuses;
        [XmlIgnore]
        public List<SimpleBonus> BonusesLvl1;
        [XmlIgnore]
        public List<SimpleBonus> BonusesLvl2;
        [XmlAnyElement]
        public List<XmlElement> XmlElements;
        public void PostDeserialize()
        {
            Bonuses = new List<SimpleBonus>();
            BonusesLvl1 = new List<SimpleBonus>();
            BonusesLvl2 = new List<SimpleBonus>();
            RacePermitted = new List<Race>();
            ResetInstanceCooltSyncId = new List<short>();

            Name = Utility.Normalize(Name);
            Desc = Utility.Normalize(Desc);
            if (Desc != null && DataManager.Instance.Strings.Contains(Desc))
            {
                Description = DataManager.Instance.Strings[Desc];
            }
            Mask = 0;
            if (Lore)
                Mask |= (int)ItemPermission.Lore;
            if (CanExchange)
                Mask |= (int)ItemPermission.CanExchange;
            if (CanSellToNpc)
                Mask |= (int)ItemPermission.CanSellToNpc;
            if (CanDepositToCharacterWarehouse)
                Mask |= (int)ItemPermission.CanStoreCharWH;
            if (CanDepositToAccountWarehouse)
                Mask |= (int)ItemPermission.CanStoreAccountWH;
            if (CanDepositToGuildWarehouse)
                Mask |= (int)ItemPermission.CanStoreLegionWH;
            if (Breakable)
                Mask |= (int)ItemPermission.Breakable;
            if (SoulBind)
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
            if (ItemDropPermitted)
                Mask |= (int)ItemPermission.Deletable;
            if (CanDye)
                Mask |= (int)ItemPermission.CanDye;

            RobotName = Utility.Normalize(RobotName);
            RobotTemplate = DataManager.Instance.Robots[RobotName];
            ExtraCurrencyItem = Utility.Normalize(ExtraCurrencyItem);

            EnchantName = Utility.Normalize(EnchantName);
            AuthorizeName = Utility.Normalize(AuthorizeName);
            m_enchantmentTable = ItemEnchantmentService.GetItemEnchantmentTable(this);

            EnchantCpstone = Utility.Normalize(EnchantCpstone);
            m_enchantCpstoneTemplate = DataManager.Instance.EnchantCpstones[EnchantCpstone];

            EnchantSkillSetName = Utility.Normalize(EnchantSkillSetName);
            m_enchantSkills = DataManager.Instance.ExceedSkillSets[EnchantSkillSetName];

            SkillEnchantSetName = Utility.Normalize(SkillEnchantSetName);
            m_enchantSkillBoost = DataManager.Instance.ItemEnchantSkillBoosts[SkillEnchantSetName];

            SkinSkill = Utility.Normalize(SkinSkill);

            ReturnAlias = Utility.Normalize(ReturnAlias);

            GainSkillGroup1 = Utility.Normalize(GainSkillGroup1);
            GainSkillGroup2 = Utility.Normalize(GainSkillGroup2);

            GainSkillCostume1 = Utility.Normalize(GainSkillCostume1);
            GainSkillCostume2 = Utility.Normalize(GainSkillCostume2);

            if (GainSkillCostume1 != null || GainSkillCostume2 != null)
            {
                ItemAction = new AddSkinSkillAction();
            }

            PolishSetName = Utility.Normalize(PolishSetName);
            if (PolishSetName != null)
            {
                m_polishBonusSetlist = DataManager.Instance.PolishBonusSetlists[PolishSetName];
                ItemAction = new IdianAction();
            }

            RideDataName = Utility.Normalize(RideDataName);
            RideTemplate = DataManager.Instance.RideTemplates[RideDataName];

            FuncFamiliarContractName = Utility.Normalize(FuncFamiliarContractName);
            m_familiarContract = DataManager.Instance.FamiliarContracts[FuncFamiliarContractName];

            CustomSetName = Utility.Normalize(CustomSetName);
            m_customSet = DataManager.Instance.ItemCustomSetTemplates[CustomSetName];

            MultiReturnItem = Utility.Normalize(MultiReturnItem);
            m_multiReturnTemplate = DataManager.Instance.MultiReturnTemplates[MultiReturnItem];

            string[] splittedAttr;
            if (m_racePermitted != null)
            {
                splittedAttr = m_racePermitted.Split(' ');
                foreach (var race in splittedAttr)
                {
                    RacePermitted.Add(Enum.Parse<Race>(race.Replace("_", ""), true));
                }
            }
            else
            {
                RacePermitted.Add(Race.All);
            }
            if (m_resetInstanceCooltSyncId != null)
            {
                splittedAttr = m_resetInstanceCooltSyncId.Trim().Split(',');
                foreach (var id in splittedAttr)
                {
                    ResetInstanceCooltSyncId.Add(short.Parse(id));
                }
            }
            #region Bonuses
            if (m_bonusAttr1 != null)
            {
                splittedAttr = m_bonusAttr1.Split(' ');
                Bonuses.Add(new SimpleBonus
                {
                    Name = Enum.Parse<StatType>(splittedAttr[0].Replace("_", ""), true),
                    Value = splittedAttr[1].Contains('%') ? int.Parse(splittedAttr[1].Substring(0, splittedAttr[1].Length - 1)) : int.Parse(splittedAttr[1]),
                    Percent = splittedAttr[1].Contains('%')
                });
            }
            if (m_bonusAttr2 != null)
            {
                splittedAttr = m_bonusAttr2.Split(' ');
                Bonuses.Add(new SimpleBonus
                {
                    Name = Enum.Parse<StatType>(splittedAttr[0].Replace("_", ""), true),
                    Value = splittedAttr[1].Contains('%') ? int.Parse(splittedAttr[1].Substring(0, splittedAttr[1].Length - 1)) : int.Parse(splittedAttr[1]),
                    Percent = splittedAttr[1].Contains('%')
                });
            }
            if (m_bonusAttr3 != null)
            {
                splittedAttr = m_bonusAttr3.Split(' ');
                Bonuses.Add(new SimpleBonus
                {
                    Name = Enum.Parse<StatType>(splittedAttr[0].Replace("_", ""), true),
                    Value = splittedAttr[1].Contains('%') ? int.Parse(splittedAttr[1].Substring(0, splittedAttr[1].Length - 1)) : int.Parse(splittedAttr[1]),
                    Percent = splittedAttr[1].Contains('%')
                });
            }
            if (m_bonusAttr4 != null)
            {
                splittedAttr = m_bonusAttr4.Split(' ');
                Bonuses.Add(new SimpleBonus
                {
                    Name = Enum.Parse<StatType>(splittedAttr[0].Replace("_", ""), true),
                    Value = splittedAttr[1].Contains('%') ? int.Parse(splittedAttr[1].Substring(0, splittedAttr[1].Length - 1)) : int.Parse(splittedAttr[1]),
                    Percent = splittedAttr[1].Contains('%')
                });
            }
            if (m_bonusAttr5 != null)
            {
                splittedAttr = m_bonusAttr5.Split(' ');
                Bonuses.Add(new SimpleBonus
                {
                    Name = Enum.Parse<StatType>(splittedAttr[0].Replace("_", ""), true),
                    Value = splittedAttr[1].Contains('%') ? int.Parse(splittedAttr[1].Substring(0, splittedAttr[1].Length - 1)) : int.Parse(splittedAttr[1]),
                    Percent = splittedAttr[1].Contains('%')
                });
            }
            if (m_bonusAttr6 != null)
            {
                splittedAttr = m_bonusAttr6.Split(' ');
                Bonuses.Add(new SimpleBonus
                {
                    Name = Enum.Parse<StatType>(splittedAttr[0].Replace("_", ""), true),
                    Value = splittedAttr[1].Contains('%') ? int.Parse(splittedAttr[1].Substring(0, splittedAttr[1].Length - 1)) : int.Parse(splittedAttr[1]),
                    Percent = splittedAttr[1].Contains('%')
                });
            }
            if (m_bonusAttr7 != null)
            {
                splittedAttr = m_bonusAttr7.Split(' ');
                Bonuses.Add(new SimpleBonus
                {
                    Name = Enum.Parse<StatType>(splittedAttr[0].Replace("_", ""), true),
                    Value = splittedAttr[1].Contains('%') ? int.Parse(splittedAttr[1].Substring(0, splittedAttr[1].Length - 1)) : int.Parse(splittedAttr[1]),
                    Percent = splittedAttr[1].Contains('%')
                });
            }
            if (m_bonusAttr8 != null)
            {
                splittedAttr = m_bonusAttr8.Split(' ');
                Bonuses.Add(new SimpleBonus
                {
                    Name = Enum.Parse<StatType>(splittedAttr[0].Replace("_", ""), true),
                    Value = splittedAttr[1].Contains('%') ? int.Parse(splittedAttr[1].Substring(0, splittedAttr[1].Length - 1)) : int.Parse(splittedAttr[1]),
                    Percent = splittedAttr[1].Contains('%')
                });
            }
            if (m_bonusAttr9 != null)
            {
                splittedAttr = m_bonusAttr9.Split(' ');
                Bonuses.Add(new SimpleBonus
                {
                    Name = Enum.Parse<StatType>(splittedAttr[0].Replace("_", ""), true),
                    Value = splittedAttr[1].Contains('%') ? int.Parse(splittedAttr[1].Substring(0, splittedAttr[1].Length - 1)) : int.Parse(splittedAttr[1]),
                    Percent = splittedAttr[1].Contains('%')
                });
            }
            if (m_bonusAttr10 != null)
            {
                splittedAttr = m_bonusAttr10.Split(' ');
                Bonuses.Add(new SimpleBonus
                {
                    Name = Enum.Parse<StatType>(splittedAttr[0].Replace("_", ""), true),
                    Value = splittedAttr[1].Contains('%') ? int.Parse(splittedAttr[1].Substring(0, splittedAttr[1].Length - 1)) : int.Parse(splittedAttr[1]),
                    Percent = splittedAttr[1].Contains('%')
                });
            }
            if (m_bonusAttr11 != null)
            {
                splittedAttr = m_bonusAttr11.Split(' ');
                Bonuses.Add(new SimpleBonus
                {
                    Name = Enum.Parse<StatType>(splittedAttr[0].Replace("_", ""), true),
                    Value = splittedAttr[1].Contains('%') ? int.Parse(splittedAttr[1].Substring(0, splittedAttr[1].Length - 1)) : int.Parse(splittedAttr[1]),
                    Percent = splittedAttr[1].Contains('%')
                });
            }
            if (m_bonusAttr12 != null)
            {
                splittedAttr = m_bonusAttr12.Split(' ');
                Bonuses.Add(new SimpleBonus
                {
                    Name = Enum.Parse<StatType>(splittedAttr[0].Replace("_", ""), true),
                    Value = splittedAttr[1].Contains('%') ? int.Parse(splittedAttr[1].Substring(0, splittedAttr[1].Length - 1)) : int.Parse(splittedAttr[1]),
                    Percent = splittedAttr[1].Contains('%')
                });
            }
            #endregion
            #region BonusesLvl1
            if (m_bonusAttrA1 != null)
            {
                splittedAttr = m_bonusAttrA1.Split(' ');
                BonusesLvl1.Add(new SimpleBonus
                {
                    Name = Enum.Parse<StatType>(splittedAttr[0].Replace("_", ""), true),
                    Value = splittedAttr[1].Contains('%') ? int.Parse(splittedAttr[1].Substring(0, splittedAttr[1].Length - 1)) : int.Parse(splittedAttr[1]),
                    Percent = splittedAttr[1].Contains('%')
                });
            }
            if (m_bonusAttrA2 != null)
            {
                splittedAttr = m_bonusAttrA2.Split(' ');
                BonusesLvl1.Add(new SimpleBonus
                {
                    Name = Enum.Parse<StatType>(splittedAttr[0].Replace("_", ""), true),
                    Value = splittedAttr[1].Contains('%') ? int.Parse(splittedAttr[1].Substring(0, splittedAttr[1].Length - 1)) : int.Parse(splittedAttr[1]),
                    Percent = splittedAttr[1].Contains('%')
                });
            }
            if (m_bonusAttrA3 != null)
            {
                splittedAttr = m_bonusAttrA3.Split(' ');
                BonusesLvl1.Add(new SimpleBonus
                {
                    Name = Enum.Parse<StatType>(splittedAttr[0].Replace("_", ""), true),
                    Value = splittedAttr[1].Contains('%') ? int.Parse(splittedAttr[1].Substring(0, splittedAttr[1].Length - 1)) : int.Parse(splittedAttr[1]),
                    Percent = splittedAttr[1].Contains('%')
                });
            }
            if (m_bonusAttrA4 != null)
            {
                splittedAttr = m_bonusAttrA4.Split(' ');
                BonusesLvl1.Add(new SimpleBonus
                {
                    Name = Enum.Parse<StatType>(splittedAttr[0].Replace("_", ""), true),
                    Value = splittedAttr[1].Contains('%') ? int.Parse(splittedAttr[1].Substring(0, splittedAttr[1].Length - 1)) : int.Parse(splittedAttr[1]),
                    Percent = splittedAttr[1].Contains('%')
                });
            }
            #endregion
            #region BonusesLvl2
            if (m_bonusAttrB1 != null)
            {
                splittedAttr = m_bonusAttrB1.Split(' ');
                BonusesLvl2.Add(new SimpleBonus
                {
                    Name = Enum.Parse<StatType>(splittedAttr[0].Replace("_", ""), true),
                    Value = splittedAttr[1].Contains('%') ? int.Parse(splittedAttr[1].Substring(0, splittedAttr[1].Length - 1)) : int.Parse(splittedAttr[1]),
                    Percent = splittedAttr[1].Contains('%')
                });
            }
            if (m_bonusAttrB2 != null)
            {
                splittedAttr = m_bonusAttrB2.Split(' ');
                BonusesLvl2.Add(new SimpleBonus
                {
                    Name = Enum.Parse<StatType>(splittedAttr[0].Replace("_", ""), true),
                    Value = splittedAttr[1].Contains('%') ? int.Parse(splittedAttr[1].Substring(0, splittedAttr[1].Length - 1)) : int.Parse(splittedAttr[1]),
                    Percent = splittedAttr[1].Contains('%')
                });
            }
            if (m_bonusAttrB3 != null)
            {
                splittedAttr = m_bonusAttrB3.Split(' ');
                BonusesLvl2.Add(new SimpleBonus
                {
                    Name = Enum.Parse<StatType>(splittedAttr[0].Replace("_", ""), true),
                    Value = splittedAttr[1].Contains('%') ? int.Parse(splittedAttr[1].Substring(0, splittedAttr[1].Length - 1)) : int.Parse(splittedAttr[1]),
                    Percent = splittedAttr[1].Contains('%')
                });
            }
            if (m_bonusAttrB4 != null)
            {
                splittedAttr = m_bonusAttrB4.Split(' ');
                BonusesLvl2.Add(new SimpleBonus
                {
                    Name = Enum.Parse<StatType>(splittedAttr[0].Replace("_", ""), true),
                    Value = splittedAttr[1].Contains('%') ? int.Parse(splittedAttr[1].Substring(0, splittedAttr[1].Length - 1)) : int.Parse(splittedAttr[1]),
                    Percent = splittedAttr[1].Contains('%')
                });
            }
            #endregion
            if (DisassemblyItem)
            {
                if (DataManager.Instance.DisassemblyItems.Contains(Name))
                {
                    switch (DisassemblyType)
                    {
                        case DisassemblyType.Regular:
                            ItemAction = new DisassemblyAction(DataManager.Instance.DisassemblyItems[Name]);
                            break;
                        case DisassemblyType.Select:
                            ItemAction = new DisassemblySelectAction(DataManager.Instance.DisassemblyItems[Name]);
                            break;
                        case DisassemblyType.Roll:
                            break;
                        case DisassemblyType.Unk:
                            break;
                        default:
                            break;
                    }
                }
            }
            if (DyeingColor != null)
            {
                ItemAction = new DyeingAction((ColorRGB)DyeingColor, CashAvailableMinute);
            }
            if (Quest != 0)
            {
                ItemAction = new QuestAction();
            }
            if (ActivationSkill != null)
            {
                ItemAction = new SkillUseAction(ActivationSkill, ActivationLevel);
            }
            if (AssemblyItem != null)
            {
                ItemAction = new AssemblyItemAction(AssemblyItem);
            }
            if (m_bonusAddexpItem != null)
            {
                var values = m_bonusAddexpItem.Split(' ');//0 => exp, 1 => 10% or 1000 
                ItemAction = new AddExpAction(long.Parse(values[1].Split('%')[0]), values[1].Contains('%'));
            }
            if (CashTitle.HasValue)
            {
                ItemAction = new AddTitleAction(CashTitle.Value, CashAvailableMinute * 60);
            }
            if (RideTemplate != null)
            {
                ItemAction = new RideAction(RideTemplate, CastingDelay);
            }
            if (CustomIdleAnim != null || CustomJumpAnim != null || CustomRestAnim != null || CustomRunAnim != null || CustomShopAnim != null)
            {
                CustomIdleAnim = Utility.Normalize(CustomIdleAnim);
                CustomJumpAnim = Utility.Normalize(CustomJumpAnim);
                CustomRestAnim = Utility.Normalize(CustomRestAnim);
                CustomRunAnim = Utility.Normalize(CustomRunAnim);
                CustomShopAnim = Utility.Normalize(CustomShopAnim);
                ItemAction = new AddAnimationAction(AnimExpireTime, 
                    DataManager.Instance.CustomAnimations[CustomIdleAnim],
                    DataManager.Instance.CustomAnimations[CustomJumpAnim],
                    DataManager.Instance.CustomAnimations[CustomRestAnim],
                    DataManager.Instance.CustomAnimations[CustomRunAnim],
                    DataManager.Instance.CustomAnimations[CustomShopAnim]);
            }
            if (m_craftRecipeInfo != null)
            {
                m_craftRecipeInfo = Utility.Normalize(m_craftRecipeInfo);
                CraftRecipeInfo = DataManager.Instance.CombineRecipes[m_craftRecipeInfo];
            }
            var match = Regex.Match(Name, @"^\w+_ldice_(\w+)_(\d+)$", RegexOptions.IgnoreCase);
            if (match.Success)
            {
                if (match.Groups[1].Value == "dice")
                {
                    ItemAction = new AddBoardDiceAction(int.Parse(match.Groups[2].Value));
                }
                else if (match.Groups[1].Value == "reset")
                {
                    ItemAction = new AddBoardResetAction(int.Parse(match.Groups[2].Value));
                }
            }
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
        public bool IsShield => ArmorType == ArmorType.NoArmor && EquipmentSlots == EquipmentSlot.SubHand;
        public bool IsWing => EquipmentSlots == EquipmentSlot.Wings;
        public bool IsPlume => EquipmentSlots == EquipmentSlot.Plume;
        public bool IsBracelet => EquipmentSlots == EquipmentSlot.Bracelet;
        public bool IsEstima => EnchantCpstone != null;
        public bool IsStigma => (Id / 100000) == (int)BrokerItemMask.SkillRelatedStigma;
        public bool IsStackable => MaxStackCount > 1;
        public bool Enchantable => MaxEnchantValue != null || MaxEnchantValue > 0;
        public bool Authorizenable => MaxAuthorize != null || MaxAuthorize > 0;
        public bool IsKinah => Id == 182400001;
        public bool IsWeapon => EquipmentSlots.IsWeaponSlot();
        public bool IsAccessory => EquipmentSlots.IsAccessorySlot();
        public IEnchantmentTable EnchantmentTable => m_enchantmentTable;
        public EnchantCpstoneTemplate EnchantCpstoneTemplate => m_enchantCpstoneTemplate;
        public ExceedSkillSet ExceedSkillSet => m_enchantSkills;
        public EnchantSkillBoost EnchantSkillBoost => m_enchantSkillBoost;
        public PolishBonusSetlist PolishBonusSetlist => m_polishBonusSetlist;
        public ItemCustomSetTemplate CustomSet => m_customSet;
        public MultiReturnTemplate MultiReturnTemplate => m_multiReturnTemplate;
        public FamiliarContract FamiliarContract => m_familiarContract;

        public byte GetMinRestrictsLvl(PlayerClass playerClass)
        {
            switch (playerClass)
            {
                case PlayerClass.Warrior:
                    return Warrior;
                case PlayerClass.Fighter:
                    return Fighter;
                case PlayerClass.Knight:
                    return Knight;
                case PlayerClass.Scout:
                    return Scout;
                case PlayerClass.Assassin:
                    return Assassin;
                case PlayerClass.Ranger:
                    return Ranger;
                case PlayerClass.Mage:
                    return Mage;
                case PlayerClass.Wizard:
                    return Wizard;
                case PlayerClass.Elementalist:
                    return Elementalist;
                case PlayerClass.Cleric:
                    return Cleric;
                case PlayerClass.Priest:
                    return Priest;
                case PlayerClass.Chanter:
                    return Chanter;
                case PlayerClass.Engineer:
                    return Engineer;
                case PlayerClass.Rider:
                    return Rider;
                case PlayerClass.Gunner:
                    return Gunner;
                case PlayerClass.Artist:
                    return Artist;
                case PlayerClass.Bard:
                    return Bard;
                default:
                    return 0;
            }
        }
        public byte GetMaxRestrictsLvl(PlayerClass playerClass)
        {
            switch (playerClass)
            {
                case PlayerClass.Warrior:
                    return WarriorMax;
                case PlayerClass.Fighter:
                    return FighterMax;
                case PlayerClass.Knight:
                    return KnightMax;
                case PlayerClass.Scout:
                    return ScoutMax;
                case PlayerClass.Assassin:
                    return AssassinMax;
                case PlayerClass.Ranger:
                    return RangerMax;
                case PlayerClass.Mage:
                    return MageMax;
                case PlayerClass.Wizard:
                    return WizardMax;
                case PlayerClass.Elementalist:
                    return ElementalistMax;
                case PlayerClass.Cleric:
                    return ClericMax;
                case PlayerClass.Priest:
                    return PriestMax;
                case PlayerClass.Chanter:
                    return ChanterMax;
                case PlayerClass.Engineer:
                    return EngineerMax;
                case PlayerClass.Rider:
                    return RiderMax;
                case PlayerClass.Gunner:
                    return GunnerMax;
                case PlayerClass.Artist:
                    return ArtistMax;
                case PlayerClass.Bard:
                    return BardMax;
                default:
                    return byte.MaxValue;
            }
        }
        public class TradeInItem
        {
            [XmlElement("trade_in_item")]
            public string Name;
            [XmlElement("trade_in_item_count")]
            public int Count;
        }
    }
}
