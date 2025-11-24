using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Xml;
using System.Xml.Serialization;

namespace NormalizeItems
{
    public class XmlSer
    {
        [XmlElement("name")]
        public string Name;
        [XmlArray("skills")]
        [XmlArrayItem("data")]
        public string[] Skills;
    }
    [XmlRoot("item_enchant_skills")]
    public class XmlList
    {
        [XmlElement("enchant_skills")]
        public List<XmlSer> Items;
    }
    class Program
    {
        static void Main(string[] args)
        {
            XmlList xmlList = new XmlList();
            xmlList.Items = new List<XmlSer>();
            using (var reader = new StreamReader(@"C:\Users\Hikaru\Documents\Aion Mad Cat\GameWorldServer\enchantments.txt"))
            {
                while (!reader.EndOfStream)
                {
                    var line = reader.ReadLine();
                    xmlList.Items.Add(new XmlSer
                    {
                        Name = line.Split(' ')[0],
                        Skills = line.Split(' ')[1].Split(',')
                    });
                }
            }
            XmlSerializer xmlSerializer = new XmlSerializer(typeof(XmlList));
            xmlSerializer.Serialize(File.OpenWrite(@"C:\Users\Hikaru\Documents\Aion Mad Cat\GameWorldServer\Data\Templates\Skills\item_enchant_skills.xml"), xmlList);
            //List<string> names = new List<string>();
            //var ser = new XmlSerializer(typeof(ItemTemplates));
            //ItemTemplates items = (ItemTemplates)ser.Deserialize(File.OpenRead(@"D:\Aion-LFP-Project\liveforplay-aion\LiveforPlay\LiveforPlay\bin\Debug\Client\Data\Items\client_items_etc_2.xml"));
            //foreach (var field in typeof(ItemTemplate).GetFields())
            //{
            //    if (!field.FieldType.IsEquivalentTo(typeof(XmlElement)))
            //    {
            //        foreach (var template in items.Templates)
            //        {
            //            string val = Normalize((string)field.GetValue(template));
            //            val = val?.Replace("elementaldefendwater", "edwater");
            //            val = val?.Replace("elementaldefendearth", "edearth");
            //            val = val?.Replace("elementaldefendfire", "edfire");
            //            val = val?.Replace("elementaldefendair", "edair");
            //            val = val?.Replace("  ", " ");
            //            field.SetValue(template, val);
            //        }
            //    }
            //    else
            //    {
            //        foreach (var template in items.Templates)
            //        {
            //            XmlElement xmlElement = (XmlElement)field.GetValue(template);
            //            if (xmlElement != null)
            //                xmlElement.InnerXml = Normalize(xmlElement.InnerXml);
            //        }
            //    }
            //}
            ////foreach (var item in items.Templates)
            ////{
            ////    foreach (var xml in item.Other)
            ////    {
            ////        if (!names.Contains(xml.Name))
            ////        {
            ////            names.Add(xml.Name);
            ////        }
            ////    }
            ////}
            //ser.Serialize(File.Create(@"C:\Users\Hikaru\Documents\Aion Mad Cat\GameWorldServer\Data\Templates\Items\client_items_etc_2.xml"), items);
            //foreach (var item in names)
            //{
            //    Console.WriteLine(item);
            //}
            //DirectoryInfo directoryInfo = new DirectoryInfo(@"G:\Aion 4.6 C++\_AION_LIVE_MAP\map.450319\Worlds");
            //foreach (var folder in directoryInfo.GetDirectories())
            //{
            //    File.Copy(folder.GetFiles(@"world.xml")[0].FullName, @"C:\Users\Hikaru\Documents\Aion Mad Cat\GameWorldServer\Data\Templates\World\Levels\" + folder.Name + ".xml", true);
            //}
            Console.WriteLine("Fine!");
            Console.ReadLine();
        }
        public static string Normalize(string str)
        {
            if (str == null)
                return null;
            return str.ToLower().Trim().Replace("\0", "");
        }
    }
    [XmlRoot("client_items")]
    public class ItemTemplates
    {
        [XmlElement("client_item")]
        public List<ItemTemplate> Templates;

    }
    public class ItemTemplate
    {
        [XmlElement("id")]
        public string Id;
        [XmlElement("name")]
        public string Name;
        [XmlElement("desc")]
        public string Desc;
        [XmlElement("weapon_type")]
        public string WeaponType;
        [XmlElement("item_type")]
        public string ItemType;
        [XmlElement("material")]
        public string Material;
        [XmlElement("price")]
        public string Price;
        [XmlElement("luna_price")]
        public string LunaPrice;
        [XmlElement("max_stack_count")]
        public string MaxStackCount;
        [XmlElement("equipment_slots")]
        public string EquipmentSlots;
        [XmlElement("min_damage")]
        public string MinDamage;
        [XmlElement("max_damage")]
        public string MaxDamage;
        [XmlElement("str")]
        public string Str;
        [XmlElement("agi")]
        public string Agi;
        [XmlElement("kno")]
        public string Kno;
        [XmlElement("hit_accuracy")]
        public string HitAccuracy;
        [XmlElement("critical")]
        public string Critical;
        [XmlElement("parry")]
        public string Parry;
        [XmlElement("magical_skill_boost")]
        public string MagicalSkillBoost;
        [XmlElement("magical_skill_boost_resist")]
        public string MagicalSkillBoostResist;
        [XmlElement("magical_hit_accuracy")]
        public string MagicalHitAccuracy;
        [XmlElement("attack_type")]
        public string AttackType;
        [XmlElement("attack_delay")]
        public string AttackDelay;
        [XmlElement("hit_count")]
        public string HitCount;
        [XmlElement("attack_gap")]
        public string AttackGap;
        [XmlElement("attack_range")]
        public string AttackRange;
        [XmlElement("quality")]
        public string Quality;
        [XmlElement("level")]
        public string Level;
        [XmlElement("lore")]
        public string Lore;
        [XmlElement("can_exchange")]
        public string CanExchange;
        [XmlElement("can_sell_to_npc")]
        public string CanSellToNpc;
        [XmlElement("can_deposit_to_character_warehouse")]
        public string CanDepositToCharacterWarehouse;
        [XmlElement("can_deposit_to_account_warehouse")]
        public string CanDepositToAccountWarehouse;
        [XmlElement("can_deposit_to_guild_warehouse")]
        public string CanDepositToGuildWarehouse;
        [XmlElement("breakable")]
        public string Breakable;
        [XmlElement("soul_bind")]
        public string SoulBind;
        [XmlElement("remove_when_logout")]
        public string RemoveWhenLogout;
        [XmlElement("can_exchange_only_guildmember")]
        public string CanExchangeOnlyGuildmember;
        [XmlElement("gender_permitted")]
        public string GenderPermitted;
        [XmlElement("warrior")]
        public string Warrior;
        [XmlElement("scout")]
        public string Scout;
        [XmlElement("mage")]
        public string Mage;
        [XmlElement("cleric")]
        public string Cleric;
        [XmlElement("engineer")]
        public string Engineer;
        [XmlElement("artist")]
        public string Artist;
        [XmlElement("fighter")]
        public string Fighter;
        [XmlElement("knight")]
        public string Knight;
        [XmlElement("assassin")]
        public string Assassin;
        [XmlElement("ranger")]
        public string Ranger;
        [XmlElement("wizard")]
        public string Wizard;
        [XmlElement("elementalist")]
        public string Elementalist;
        [XmlElement("chanter")]
        public string Chanter;
        [XmlElement("priest")]
        public string Priest;
        [XmlElement("gunner")]
        public string Gunner;
        [XmlElement("bard")]
        public string Bard;
        [XmlElement("rider")]
        public string Rider;
        [XmlElement("option_slot_value")]
        public string OptionSlotValue;
        [XmlElement("special_slot_value")]
        public string SpecialSlotValue;
        [XmlElement("option_slot_bonus")]
        public string OptionSlotBonus;
        [XmlElement("bonus_apply")]
        public string BonusApply;
        [XmlElement("no_enchant")]
        public string NoEnchant;
        [XmlElement("max_enchant_value")]
        public string MaxEnchantValue;
        [XmlElement("can_proc_enchant")]
        public string CanProcEnchant;
        [XmlElement("can_composite_weapon")]
        public string CanCompositeWeapon;
        [XmlElement("cannot_changeskin")]
        public string CannotChangeskin;
        [XmlElement("cash_item")]
        public string CashItem;
        [XmlElement("can_split")]
        public string CanSplit;
        [XmlElement("item_drop_permitted")]
        public string ItemDropPermitted;
        [XmlElement("can_ap_extraction")]
        public string CanApExtraction;
        [XmlElement("can_polish")]
        public string CanPolish;
        [XmlElement("polish_burn_on_attack")]
        public string PolishBurnOnAttack;
        [XmlElement("polish_burn_on_defend")]
        public string PolishBurnOnDefend;
        [XmlElement("oversea_only")]
        public string OverseaOnly;
        [XmlElement("race_permitted")]
        public string RacePermitted;
        [XmlElement("exceed_enchant")]
        public string ExceedEnchant;
        [XmlElement("basic_length")]
        public string BasicLength;
        [XmlElement("cannot_extraction")]
        public string CannotExtraction;
        [XmlElement("bonus_attr1")]
        public string BonusAttr1;
        [XmlElement("bonus_attr2")]
        public string BonusAttr2;
        [XmlElement("bonus_attr3")]
        public string BonusAttr3;
        [XmlElement("enchant_skill_set_name")]
        public string EnchantSkillSetName;
        [XmlElement("bm_restrict_category")]
        public string BmRestrictCategory;
        [XmlElement("disposable_trade_item")]
        public string DisposableTradeItem;
        [XmlElement("disposable_trade_item_count")]
        public string DisposableTradeItemCount;
        [XmlElement("custom_set_name")]
        public string CustomSetName;
        [XmlElement("temporary_exchange_time")]
        public string TemporaryExchangeTime;
        [XmlElement("can_pack_count")]
        public string CanPackCount;
        [XmlElement("bonus_attr4")]
        public string BonusAttr4;
        [XmlElement("abyss_point")]
        public string AbyssPoint;
        [XmlElement("bonus_attr12")]
        public string BonusAttr12;
        [XmlElement("abyss_item")]
        public string AbyssItem;
        [XmlElement("abyss_item_count")]
        public string AbyssItemCount;
        [XmlElement("tooltip_type")]
        public string TooltipType;
        [XmlElement("skin_skill")]
        public string SkinSkill;
        [XmlElement("basic_skill_set_name")]
        public string BasicSkillSetName;
        [XmlElement("enchant_type")]
        public string EnchantType;
        [XmlElement("bonus_attr5")]
        public string BonusAttr5;
        [XmlElement("warrior_max")]
        public string WarriorMax;
        [XmlElement("scout_max")]
        public string ScoutMax;
        [XmlElement("mage_max")]
        public string MageMax;
        [XmlElement("cleric_max")]
        public string ClericMax;
        [XmlElement("engineer_max")]
        public string EngineerMax;
        [XmlElement("artist_max")]
        public string ArtistMax;
        [XmlElement("fighter_max")]
        public string FighterMax;
        [XmlElement("knight_max")]
        public string KnightMax;
        [XmlElement("assassin_max")]
        public string AssassinMax;
        [XmlElement("ranger_max")]
        public string RangerMax;
        [XmlElement("wizard_max")]
        public string WizardMax;
        [XmlElement("elementalist_max")]
        public string ElementalistMax;
        [XmlElement("chanter_max")]
        public string ChanterMax;
        [XmlElement("priest_max")]
        public string PriestMax;
        [XmlElement("gunner_max")]
        public string GunnerMax;
        [XmlElement("bard_max")]
        public string BardMax;
        [XmlElement("rider_max")]
        public string RiderMax;
        [XmlElement("max_enchant_bonus")]
        public string MaxEnchantBonus;
        [XmlElement("extra_currency_item")]
        public string ExtraCurrencyItem;
        [XmlElement("extra_currency_item_count")]
        public string ExtraCurrencyItemCount;
        [XmlElement("bonus_attr6")]
        public string BonusAttr6;
        [XmlElement("bonus_attr7")]
        public string BonusAttr7;
        [XmlElement("bonus_attr8")]
        public string BonusAttr8;
        [XmlElement("extract_skin_type")]
        public string ExtractSkinType;
        [XmlElement("confirm_to_delete_cash_item")]
        public string ConfirmToDeleteCashItem;
        [XmlElement("cash_available_minute")]
        public string CashAvailableMinute;
        [XmlElement("expire_time")]
        public string ExpireTime;
        [XmlElement("item_highdeva")]
        public string ItemHighdeva;
        [XmlElement("charge_way")]
        public string ChargeWay;
        [XmlElement("charge_level")]
        public string ChargeLevel;
        [XmlElement("charge_price1")]
        public string ChargePrice1;
        [XmlElement("bonus_attr_a1")]
        public string BonusAttrA1;
        [XmlElement("bonus_attr_a2")]
        public string BonusAttrA2;
        [XmlElement("bonus_attr_a3")]
        public string BonusAttrA3;
        [XmlElement("bonus_attr_a4")]
        public string BonusAttrA4;
        [XmlElement("burn_on_attack")]
        public string BurnOnAttack;
        [XmlElement("burn_on_defend")]
        public string BurnOnDefend;
        [XmlElement("recommend_rank")]
        public string RecommendRank;
        [XmlElement("usable_rank_min")]
        public string UsableRankMin;
        [XmlElement("purchable_rank_min")]
        public string PurchableRankMin;
        [XmlElement("charge_price2")]
        public string ChargePrice2;
        [XmlElement("bonus_attr_b1")]
        public string BonusAttrB1;
        [XmlElement("bonus_attr_b2")]
        public string BonusAttrB2;
        [XmlElement("bonus_attr_b3")]
        public string BonusAttrB3;
        [XmlElement("bonus_attr_b4")]
        public string BonusAttrB4;
        [XmlElement("trade_in_item_list")]
        public XmlElement trade_in_item_list;
        [XmlElement("trade_in_price")]
        public string TradeInPrice;
        [XmlElement("trade_in_abyss_point")]
        public string TradeInAbyssPoint;
        [XmlElement("random_option_set")]
        public string RandomOptionSet;
        [XmlElement("reidentify_count")]
        public string ReidentifyCount;
        [XmlElement("usable_rank_max")]
        public string UsableRankMax;
        [XmlElement("skill_enchant_set_name")]
        public string SkillEnchantSetName;
        [XmlElement("cannot_matter_option")]
        public string CannotMatterOption;
        [XmlElement("bonus_attr9")]
        public string BonusAttr9;
        [XmlElement("enchant_name")]
        public string EnchantName;
        [XmlElement("bonus_attr10")]
        public string BonusAttr10;
        [XmlElement("max_authorize")]
        public string MaxAuthorize;
        [XmlElement("authorize_type")]
        public string AuthorizeType;
        [XmlElement("authorize_name")]
        public string AuthorizeName;
        [XmlElement("can_change_permanent")]
        public string CanChangePermanent;
        [XmlElement("bonus_attr11")]
        public string BonusAttr11;
        [XmlElement("disuse_item")]
        public string DisuseItem;
        [XmlElement("disuse_item_master_rate")]
        public string DisuseItemMasterRate;
        [XmlElement("data")]
        public XmlElement data;
        [XmlElement("robot_name")]
        public string RobotName;
        [XmlElement("magical_resist")]
        public string MagicalResist;
        [XmlElement("magical_defend")]
        public string MagicalDefend;
        [XmlElement("physical_defend")]
        public string PhysicalDefend;
        [XmlElement("block")]
        public string Block;
        [XmlElement("dodge")]
        public string Dodge;
        [XmlElement("authorize_condition")]
        public string AuthorizeCondition;
        [XmlElement("parts_slot_bonus_value")]
        public string PartsSlotBonusValue;
        [XmlElement("parts_slot_type")]
        public string PartsSlotType;
        [XmlElement("parts_slot_value")]
        public string PartsSlotValue;
        [XmlElement("extra_inventory")]
        public string ExtraInventory;
        [XmlElement("quest")]
        public string Quest;
        [XmlElement("quest_label")]
        public string QuestLabel;
        [XmlElement("guild_level_permitted")]
        public string GuildLevelPermitted;
        [XmlElement("gain_skill_group1")]
        public string GainSkillGroup1;
        [XmlElement("stigma_type")]
        public string StigmaType;
        [XmlElement("gain_skill_group2")]
        public string GainSkillGroup2;
        [XmlElement("tool_type")]
        public string ToolType;
        [XmlElement("combineskill")]
        public string Combineskill;
        [XmlElement("category")]
        public string Category;
        [XmlElement("boost_material")]
        public string BoostMaterial;
        [XmlElement("boost_material_num")]
        public string BoostMaterialNum;
        [XmlElement("disassembly_item")]
        public string DisassemblyItem;
        [XmlElement("activation_mode")]
        public string ActivationMode;
        [XmlElement("activation_count")]
        public string ActivationCount;
        [XmlElement("breakdown")]
        public string Breakdown;
        [XmlElement("activate_target")]
        public string ActivateTarget;
        [XmlElement("use_delay_type_id")]
        public string UseDelayTypeId;
        [XmlElement("use_delay")]
        public string UseDelay;
        [XmlElement("casting_delay")]
        public string CastingDelay;
        [XmlElement("target_item_category")]
        public string TargetItemCategory;
        [XmlElement("ap_extraction_rate")]
        public string ApExtractionRate;
        [XmlElement("sub_enchant_material_many")]
        public string SubEnchantMaterialMany;
        [XmlElement("package_permitted")]
        public string PackagePermitted;
        [XmlElement("polish_set_name")]
        public string PolishSetName;
        [XmlElement("sub_enchant_material_effect_type")]
        public string SubEnchantMaterialEffectType;
        [XmlElement("sub_enchant_material_effect")]
        public string SubEnchantMaterialEffect;
        [XmlElement("target_item_level_min")]
        public string TargetItemLevelMin;
        [XmlElement("target_item_level_max")]
        public string TargetItemLevelMax;
        [XmlElement("reidentify_type")]
        public string ReidentifyType;
        [XmlElement("reidentify_count_not_decrease")]
        public string ReidentifyCountNotDecrease;
        [XmlElement("authorize_reset_type")]
        public string AuthorizeResetType;
        [XmlElement("stat_enchant_type1")]
        public string StatEnchantType1;
        [XmlElement("stat_enchant_value1")]
        public string StatEnchantValue1;
        [XmlElement("stat_enchant_type2")]
        public string StatEnchantType2;
        [XmlElement("stat_enchant_value2")]
        public string StatEnchantValue2;
        [XmlElement("stat_enchant_type3")]
        public string StatEnchantType3;
        [XmlElement("stat_enchant_value3")]
        public string StatEnchantValue3;
        [XmlElement("stat_enchant_type4")]
        public string StatEnchantType4;
        [XmlElement("stat_enchant_value4")]
        public string StatEnchantValue4;
        [XmlElement("stat_enchant_type5")]
        public string StatEnchantType5;
        [XmlElement("stat_enchant_value5")]
        public string StatEnchantValue5;
        [XmlElement("target_parts_slot_type")]
        public string TargetPartsSlotType;
        [XmlElement("proc_enchant_skill")]
        public string ProcEnchantSkill;
        [XmlElement("proc_enchant_skill_level")]
        public string ProcEnchantSkillLevel;
        [XmlElement("proc_enchant_effect_occur_prob")]
        public string ProcEnchantEffectOccurProb;
        [XmlElement("proc_enchant_effect_occur_left_prob")]
        public string ProcEnchantEffectOccurLeftProb;
        [XmlElement("proc_enchant_break_prob")]
        public string ProcEnchantBreakProb;
        [XmlElement("proc_enchant_non_break_count")]
        public string ProcEnchantNonBreakCount;
        [XmlElement("charge_capacity")]
        public string ChargeCapacity;
        [XmlElement("unit_sell_count")]
        public string UnitSellCount;
        [XmlElement("weapon_boost_value")]
        public string WeaponBoostValue;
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
        public string ActivationLevel;
        [XmlElement("activate_target_race")]
        public string ActivateTargetRace;
        [XmlElement("drop_each_member")]
        public string DropEachMember;
        [XmlElement("armor_type")]
        public string ArmorType;
        [XmlElement("equip_type")]
        public string EquipType;
        [XmlElement("difficulty")]
        public string Difficulty;
        [XmlElement("can_dye")]
        public string CanDye;
        [XmlElement("use_emblem")]
        public string UseEmblem;
        [XmlElement("booster_wing")]
        public string BoosterWing;
        [XmlElement("func_pet_name")]
        public string FuncPetName;
        [XmlElement("func_pet_dur_minute")]
        public string FuncPetDurMinute;

        [XmlElement("default_color_m")]
        public string DefaultColorM;
        [XmlElement("default_color_f")]
        public string DefaultColorF;
        [XmlElement("damage_reduce")]
        public string DamageReduce;
        [XmlElement("reduce_max")]
        public string ReduceMax;
        [XmlElement("max_hp")]
        public string MaxHp;
        [XmlElement("physical_critical_reduce_rate")]
        public string PhysicalCriticalReduceRate;
        [XmlElement("equiplevel_adj_bonus_min")]
        public string EquiplevelAdjBonusMin;
        [XmlElement("equiplevel_adj_bonus_max")]
        public string EquiplevelAdjBonusMax;
        [XmlElement("equiplevel_adj_bonus_prob")]
        public string EquiplevelAdjBonusProb;
        [XmlElement("equiplevel_adj_bonus_prob_rivision")]
        public string EquiplevelAdjBonusProbRivision;
        [XmlElement("exclusive_attribute1")]
        public string ExclusiveAttribute1;
        [XmlElement("exclusive_attribute2")]
        public string ExclusiveAttribute2;
        [XmlElement("exclusive_attribute3")]
        public string ExclusiveAttribute3;
        [XmlElement("exclusive_attribute4")]
        public string ExclusiveAttribute4;
        [XmlElement("highreform_input_groupset")]
        public string HighreformInputGroupset;
        [XmlElement("highreform_output_groupset")]
        public string HighreformOutputGroupset;
        [XmlElement("limit_attribute1")]
        public string LimitAttribute1;
        [XmlElement("limit_attribute_value1")]
        public string LimitAttributeValue1;
        [XmlElement("limit_attribute2")]
        public string LimitAttribute2;
        [XmlElement("limit_attribute_value2")]
        public string LimitAttributeValue2;
        [XmlElement("no_care_destroy")]
        public string NoCareDestroy;
        [XmlElement("gathering_point")]
        public string GatheringPoint;
        [XmlElement("disassembly_type")]
        public string DisassemblyType;
        [XmlElement("craft_recipe_info")]
        public string CraftRecipeInfo;
        [XmlElement("default_prohibit")]
        public string DefaultProhibit;
        [XmlElement("doping_pet_useable")]
        public string DopingPetUseable;
        [XmlElement("ownership_world")]
        public string OwnershipWorld;
        [XmlElement("ride_usable")]
        public string RideUsable;
        [XmlElement("return_alias")]
        public string ReturnAlias;
        [XmlElement("return_worldid")]
        public string ReturnWorldid;
        [XmlElement("bonus_addexp_item")]
        public string BonusAddexpItem;
        [XmlElement("multi_return_item")]
        public string MultiReturnItem;
        [XmlElement("round_return_item")]
        public string RoundReturnItem;
        [XmlElement("cash_social")]
        public string CashSocial;
        [XmlElement("cash_title")]
        public string CashTitle;
        [XmlElement("auto_use_on_mail_get_item")]
        public string AutoUseOnMailGetItem;
        [XmlElement("inven_warehouse_max_extendlevel")]
        public string InvenWarehouseMaxExtendlevel;
        [XmlElement("housing_change_size")]
        public string HousingChangeSize;
        [XmlElement("cosmetic_name")]
        public string CosmeticName;
        [XmlElement("coupon_item")]
        public string CouponItem;
        [XmlElement("coupon_item_count")]
        public string CouponItemCount;
        [XmlElement("toy_pet_name")]
        public string ToyPetName;
        [XmlElement("enchant_cpstone")]
        public string EnchantCpstone;
        [XmlElement("reset_instance_coolt_sync_id")]
        public string ResetInstanceCooltSyncId;
        [XmlElement("recovery_instance_count")]
        public string RecoveryInstanceCount;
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
        public string AnimExpireTime;
        [XmlElement("custom_shop_anim")]
        public string CustomShopAnim;
        [XmlElement("f2p_pack_name")]
        public string F2pPackName;
        [XmlElement("f2p_pack_available")]
        public string F2pPackAvailable;
        [XmlElement("trial_user_can_vendor_buy")]
        public string TrialUserCanVendorBuy;
        [XmlElement("char_bm_name")]
        public string CharBmName;
        [XmlElement("char_bm_available_duration")]
        public string CharBmAvailableDuration;
        [XmlElement("char_bm_unique")]
        public string CharBmUnique;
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

        //[XmlAnyElement]
        //public List<XmlElement> Other;

    }
}
