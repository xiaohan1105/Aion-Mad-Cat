using Common.Models;
using Common.Utilities;
using GameWorldServer.Data;
using GameWorldServer.Model.Abyss.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Templates;
using GameWorldServer.Model.Craft.Enums;
using GameWorldServer.Model.Trade.Enums;
using System;
using System.Collections.Generic;
using System.Xml;
using System.Xml.Serialization;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs.Templates
{
    public class NpcTemplate : ITemplate, ICreatureTemplate
    {
        [XmlElement("id")]
        public int Id { get; set; }
        [XmlElement("name")]
        public string m_name;
        [XmlIgnore]
        public int m_nameId = 0;
        [XmlElement("desc")]
        public string Description;
        [XmlElement("npc_title")]
        public string NpcTitle;
        [XmlIgnore]
        public int NpcTitleId = 0;
        [XmlElement("init_state")]
        public string m_InitState;
        [XmlIgnore]
        public CreatureState InitState = 0;
        [XmlElement("visible_equipments")]
        public NpcEquipments VisibleEquipments;
        [XmlElement("bound_radius")]
        public BoundRadius m_boundRadius;
        [XmlElement("move_speed_normal_walk")]
        public float MoveSpeedNormalWalk = 6f;
        [XmlElement("move_speed_normal_run")]
        public float MoveSpeedNormalRun = 6f;
        [XmlElement("move_speed_combat_run")]
        public float MoveSpeedCombatRun = 6f;
        [XmlElement("pushed_range")]
        public float PushedRange;
        [XmlElement("dual")]
        public short dual;
        [XmlElement("level")]
        public byte level;
        [XmlElement("exp")]
        public string m_exp;
        [XmlIgnore]
        public double Exp = 0;
        [XmlElement("dp")]
        public short DamagePoint;
        [XmlElement("max_hp")]
        public int MaxHp;
        [XmlElement("hpgauge_level")]
        public int hpgauge_level;
        [XmlElement("hp_regen")]
        public int HpRegen;
        [XmlElement("physical_attack")]
        public int PhysicalAttack;
        [XmlElement("physical_defend")]
        public int PhysicalDefend;
        [XmlElement("magical_attack")]
        public int MagicalAttack;
        [XmlElement("magical_defend")]
        public int MagicalDefend;
        [XmlElement("magical_resist")]
        public int MagicalResist;
        [XmlElement("min_damage")]
        public int MinDamage;
        [XmlElement("max_damage")]
        public int MaxDamage;
        [XmlElement("magical_skill_boost")]
        public int MagicalSkillBoost;
        [XmlElement("magical_skill_boost_resist")]
        public int MagicalSkillBoostResist;
        [XmlElement("hit_count")]
        public int HitCount;
        [XmlElement("attack_delay")]
        public int AttackDelay = 2000;
        [XmlElement("hit_accuracy")]
        public int HitAccuracy;
        [XmlElement("magical_hit_accuracy")]
        public int MagicalHitAccuracy;
        [XmlElement("critical")]
        public int Critical;
        [XmlElement("magical_critical")]
        public int MagicalCritical;
        [XmlElement("concentration")]
        public int Concentration;
        [XmlElement("dodge")]
        public int Dodge;
        [XmlElement("parry")]
        public int Parry;
        [XmlElement("block")]
        public int Block;
        [XmlElement("dp_reduce")]
        public int DamagePointReduce;
        [XmlElement("glory_point")]
        public int GloryPoint;
        [XmlElement("abyss_point")]
        public int AbyssPoint;
        [XmlElement("abyss_rank")]
        public int abyss_rank;
        [XmlElement("cancel_level")]
        public int cancel_level;
        #region Master stat rates
        [XmlElement("master_item_max_hp_ratio")]
        public int MasterItemMaxHpRatio;
        [XmlElement("master_item_max_hp_limit")]
        public int MasterItemMaxHpLimit;
        [XmlElement("master_item_hpregenRatio")]
        public int MasterItemHpRegenRatio;
        [XmlElement("master_item_hpregenLimit")]
        public int MasterItemHpRegenLimit;
        [XmlElement("master_item_physical_attackRatio")]
        public int MasterItemPhysicalAttackRatio;
        [XmlElement("master_item_physical_attackLimit")]
        public int MasterItemPhysicalAttackLimit;
        [XmlElement("master_item_critical_ratio")]
        public int MasterItemCriticalRatio;
        [XmlElement("master_item_criticalLimit")]
        public int MasterItemCriticalLimit;
        [XmlElement("master_item_hit_accuracy_ratio")]
        public int MasterItemHitAccuracyRatio;
        [XmlElement("master_item_hit_accuracyLimit")]
        public int MasterItemHitAccuracyLimit;
        [XmlElement("master_item_dodgeRatio")]
        public int MasterItemDodgeRatio;
        [XmlElement("master_item_dodgeLimit")]
        public int MasterItemDodgeLimit;
        [XmlElement("master_item_parry_ratio")]
        public int MasterItemParryRatio;
        [XmlElement("master_item_parryLimit")]
        public int MasterItemParryLimit;
        [XmlElement("master_item_blockRatio")]
        public int MasterItemBlockRatio;
        [XmlElement("master_item_blockLimit")]
        public int MasterItemBlockLimit;
        [XmlElement("master_item_physical_defendRatio")]
        public int MasterItemPhysicalDefendRatio;
        [XmlElement("master_item_physical_defendLimit")]
        public int MasterItemPhysicalDefendLimit;
        [XmlElement("master_item_magical_attackRatio")]
        public int MasterItemMagicalAttackRatio;
        [XmlElement("master_item_magical_attackLimit")]
        public int MasterItemMagicalAttackLimit;
        [XmlElement("master_item_magical_defendRatio")]
        public int MasterItemMagicalDefendRatio;
        [XmlElement("master_item_magical_defendLimit")]
        public int MasterItemMagicalDefendLimit;
        [XmlElement("master_item_magical_skill_boostRatio")]
        public int MasterItemMagicalSkillBoostRatio;
        [XmlElement("master_item_magical_skill_boostLimit")]
        public int MasterItemMagicalSkillBoostLimit;
        [XmlElement("master_item_magical_skill_boost_resistRatio")]
        public int MasterItemMagicalSkillBoostResistRatio;
        [XmlElement("master_item_magical_skill_boost_resistLimit")]
        public int MasterItemMagicalSkillBoostResistLimit;
        [XmlElement("master_item_magical_critical_ratio")]
        public int MasterItemMagicalCriticalRatio;
        [XmlElement("master_item_magical_criticalLimit")]
        public int MasterItemMagicalCriticalLimit;
        [XmlElement("master_item_magical_hit_accuracy_ratio")]
        public int MasterItemMagicalHitAccuracyRatio;
        [XmlElement("master_item_magical_hit_accuracyLimit")]
        public int MasterItemMagicalHitAccuracyLimit;
        [XmlElement("master_item_magical_resistRatio")]
        public int MasterItemMagicalResistRatio;
        [XmlElement("master_item_magical_resistLimit")]
        public int MasterItemMagicalResistLimit;
        [XmlElement("master_item_elemental_defend_lightRatio")]
        public int MasterItemElementalDefendLightRatio;
        [XmlElement("master_item_elemental_defend_lightLimit")]
        public int MasterItemElementalDefendLightLimit;
        [XmlElement("master_item_elemental_defend_darkRatio")]
        public int MasterItemElementalDefendDarkRatio;
        [XmlElement("master_item_elemental_defend_darkLimit")]
        public int MasterItemElementalDefendDarkLimit;
        [XmlElement("master_item_elemental_defend_fireRatio")]
        public int MasterItemElementalDefendFireRatio;
        [XmlElement("master_item_elemental_defend_fireLimit")]
        public int MasterItemElementalDefendFireLimit;
        [XmlElement("master_item_elemental_defend_waterRatio")]
        public int MasterItemElementalDefendWaterRatio;
        [XmlElement("master_item_elemental_defend_water_limit")]
        public int MasterItemElementalDefendWaterLimit;
        [XmlElement("master_item_elemental_defend_airRatio")]
        public int MasterItemElementalDefendAirRatio;
        [XmlElement("master_item_elemental_defend_air_limit")]
        public int MasterItemElementalDefendAirLimit;
        [XmlElement("master_item_elemental_defend_earth_ratio")]
        public int MasterItemElementalDefendEarthRatio;
        [XmlElement("master_item_elemental_defend_earthLimit")]
        public int MasterItemElementalDefendEarthLimit;
        [XmlElement("master_item_concentrationRatio")]
        public int MasterItemConcentrationRatio;
        [XmlElement("master_item_concentrationLimit")]
        public int MasterItemConcentrationLimit;
        [XmlElement("master_item_heal_skill_boostRatio")]
        public int MasterItemHealSkillBoostRatio;
        [XmlElement("master_item_heal_skill_boostLimit")]
        public int MasterItemHealSkillBoostLimit;
        [XmlElement("master_item_physical_critical_reduce_rateRatio")]
        public int MasterItemPhysicalCriticalReduceRateRatio;
        [XmlElement("master_item_physical_critical_reduce_rateLimit")]
        public int MasterItemPhysicalCriticalReduceRateLimit;
        [XmlElement("master_item_physical_critical_damage_reduceRatio")]
        public int MasterItemPhysicalCriticalDamageReduceRatio;
        [XmlElement("master_item_physical_critical_damage_reduceLimit")]
        public int MasterItemPhysicalCriticalDamageReduceLimit;
        [XmlElement("master_item_magical_critical_reduce_rateRatio")]
        public int MasterItemMagicalCriticalReduceRateRatio;
        [XmlElement("master_item_magical_critical_reduce_rateLimit")]
        public int MasterItemMagicalCriticalReduceRateLimit;
        [XmlElement("master_item_magical_critical_damage_reduceRatio")]
        public int MasterItemMagicalCriticalDamageReduceRatio;
        [XmlElement("master_item_magical_critical_damage_reduceLimit")]
        public int MasterItemMagicalCriticalDamageReduceLimit;
        #endregion
        [XmlElement("ai_name")]
        public string AiName;
        [XmlElement("quest_ai_name")]
        public string QuestAiName;
        [XmlElement("tribe")]
        public string Tribe;
        [XmlElement("race_type")]
        public string RaceType;
        [XmlElement("npc_function_type")]
        public string m_npcFunctionType;
        [XmlIgnore]
        public NpcFunctionType NpcFunctionType = NpcFunctionType.None;
        [XmlIgnore]
        public NpcTradeType NpcTradeType = NpcTradeType.None;
        [XmlElement("max_enemy_count")]
        public short max_enemy_count;
        [XmlElement("sensory_range")]
        public float SensoryRange;
        [XmlElement("sensory_range_short")]
        public float sensory_range_short;
        [XmlElement("sensory_angle")]
        public short SensoryAngle;
        [XmlElement("talking_distance")]
        public float TalkingDistance;
        [XmlElement("airlines_name")]
        public string AirlinesName;
        [XmlElement("gather_skill_levelup")]
        public CombineSkill GatherSkillLevelup;
        [XmlArray("skills")]
        [XmlArrayItem("data")]
        public SkillData[] NpcSkills;
        [XmlElement("items_info")]
        public ItemsInfo ItemsInfos;
        [XmlElement("trade_info")]//TODO extra_currency_trade_info, abyss_trade_info
        public NpcTradeInfo TradeInfo;
        [XmlElement("abyss_trade_info")]//TODO extra_currency_trade_info, abyss_trade_info
        public NpcAbyssTradeInfo AbyssTradeInfo;
        [XmlElement("extra_currency_trade_info")]//TODO extra_currency_trade_info, abyss_trade_info
        public NpcExtraCurrencyTradeInfo ExtraCurrencyTradeInfo;
        [XmlElement("abyss_npc_type")]//TODO door, shield on-off, etc...
        public AbyssNpcType AbyssNpcType = AbyssNpcType.None;

        [XmlAnyElement]
        public List<XmlElement> OtherElements;

        public string TribeName => Tribe;
        public int ModelId => Id;
        public byte Level => level;
        public string Name => m_name;
        public int NameId => m_nameId;
        public Race Race => _race;
        public BoundRadius BoundRadius => m_boundRadius;

        Race _race;
        public void PostDeserialize()
        {
            m_name = Utility.Normalize(m_name);
            Description = Utility.Normalize(Description);
            AiName = Utility.Normalize(AiName);
            if(m_exp != null)
                Exp = double.Parse(m_exp.Replace(".", ","));
            if (m_InitState != null)
                InitState = Enum.Parse<CreatureState>(m_InitState, true);
            if (RaceType == "")
            {
                _race = Race.None;
            }
            NpcFunctionType functionType;
            if (m_npcFunctionType != null)
            {
                if(Enum.TryParse(m_npcFunctionType.Replace("_", ""),  true, out functionType))
                {
                    NpcFunctionType = functionType;
                }
            }
            if (Description != null && DataManager.Instance.Strings.Contains(Description))
            {
                m_nameId = DataManager.Instance.Strings.GetData(Description).Id;
            }
            else if (Description != null)
            {
                Log.Warn($"{Id} Not found desc by name: {Description}");
            }
            NpcTitle = Utility.Normalize(NpcTitle);
            if (NpcTitle != null && DataManager.Instance.Strings.Contains(NpcTitle))
            {
                NpcTitleId = DataManager.Instance.Strings[NpcTitle].Id;
            }
            else if (NpcTitle != null)
            {
                Log.Warn($"{Id} Not found npc title by name: {NpcTitle}");
            }
            Tribe = Utility.Normalize(Tribe);
            if (m_boundRadius == null)
            {
                m_boundRadius = BoundRadius.Default;
                Log.Warn($"{Id} BoundRadius is null");
            }
            AirlinesName = Utility.Normalize(AirlinesName);
            VisibleEquipments?.PostDeserialize();
            ItemsInfos?.PostDeserialize();
            if(TradeInfo != null)
            {
                NpcTradeType = NpcTradeType.Kinah;
                TradeInfo.PostDeserialize();
            }
            if (AbyssTradeInfo != null)
            {
                NpcTradeType = NpcTradeType.Abyss;
                AbyssTradeInfo.PostDeserialize();
            }
            if (ExtraCurrencyTradeInfo != null)
            {
                NpcTradeType = NpcTradeType.Token1;
                ExtraCurrencyTradeInfo.PostDeserialize();
            }
        }

        public class SkillData
        {
            [XmlElement("skill_name")]
            public string SkillName;
            [XmlElement("skill_level")]
            public ushort SkillLevel;
            [XmlElement("skill_rate")]
            public int SkillRate;
            [XmlElement("skill_count")]
            public short SkillCount;
        }
        public class NpcTradeInfo
        {
            [XmlArray("tab_list")]
            [XmlArrayItem("data")]
            public TradeTab[] TabInfos;

            [XmlElement("sell_price_rate")]
            public float SellPriceRate;
            [XmlElement("buy_price_rate")]
            public float BuyPriceRate;
            public void PostDeserialize()
            {
                if(TabInfos != null)
                {
                    foreach (var tab in TabInfos)
                    {
                        tab.PostDeserialize();
                    }
                }
            }
            public class TradeTab
            {
                [XmlElement("tab")]
                public string TabName;

                public void PostDeserialize()
                {
                    TabName = Utility.Normalize(TabName);
                }
            }
        }
        public class NpcAbyssTradeInfo
        {
            [XmlArray("tab_list")]
            [XmlArrayItem("data")]
            public ATradeTab[] TabInfos;

            [XmlElement("sell_price_rate")]
            public float SellPriceRate;
            [XmlElement("buy_price_rate")]
            public float BuyPriceRate;
            public void PostDeserialize()
            {
                if(TabInfos != null)
                {
                    foreach (var tab in TabInfos)
                    {
                        tab.PostDeserialize();
                    }
                }
            }
            public class ATradeTab
            {
                [XmlElement("atab")]
                public string TabName;

                public void PostDeserialize()
                {
                    TabName = Utility.Normalize(TabName);
                }
            }
        }
        public class NpcExtraCurrencyTradeInfo
        {
            [XmlArray("tab_list")]
            [XmlArrayItem("data")]
            public ETradeTab[] TabInfos;

            [XmlElement("sell_price_rate")]
            public float SellPriceRate;
            [XmlElement("buy_price_rate")]
            public float BuyPriceRate;
            public void PostDeserialize()
            {
                if(TabInfos != null)
                {
                    foreach (var tab in TabInfos)
                    {
                        tab.PostDeserialize();
                    }
                }
            }
            public class ETradeTab
            {
                [XmlElement("etab")]
                public string TabName;

                public void PostDeserialize()
                {
                    TabName = Utility.Normalize(TabName);
                }
            }
        }
        public class ItemsInfo
        {
            [XmlElement("min_cash_amount")]
            public int MinCashAmount = 0;
            [XmlElement("max_cash_amount")]
            public int MaxCashAmount = 0;
            /// <summary>
            /// 100.000 = 1%, 1 = 0,00001%
            /// </summary>
            [XmlElement("cash_drop_prob")]
            public int CashRropProb = -1;
            [XmlArray("drop_groups")]
            [XmlArrayItem("data")]
            public DropGroup[] DropGroups;
            [XmlArray("items")]
            [XmlArrayItem("data")]
            public DropItem[] DropItems;
            [XmlArray("common_drops")]
            [XmlArrayItem("data")]
            public CommonDrop[] CommonDrops;
            public void PostDeserialize()
            {
                if(DropItems != null)
                {
                    foreach (var item in DropItems)
                    {
                        item.PostDeserialize();
                    }
                }
                if (CommonDrops != null)
                {
                    foreach (var drop in CommonDrops)
                    {
                        drop.PostDeserialize();
                    }
                }
                if(DropGroups == null)
                {
                    DropGroups = new DropGroup[] 
                    { 
                        new DropGroup { DropGroupMin = 0, DropGroupMax = 1 }, 
                        new DropGroup { DropGroupMin = 0, DropGroupMax = 1 } 
                    };
                }
            }
            public class DropGroup
            {
                [XmlElement("drop_group_min")]
                public short DropGroupMin;
                [XmlElement("drop_group_max")]
                public short DropGroupMax;
            }
            public class DropItem
            {
                [XmlElement("item")]
                public string ItemName;
                [XmlElement("item_count")]
                public uint Count = 1;
                [XmlElement("prob")]
                public int Prob = -1;//100.000 = 1%, 1 = 0,00001%
                [XmlElement("drop_attribute")]
                public string DropAttribute;
                [XmlElement("drop_group_idx")]
                public byte DropGroupIdx;
                public void PostDeserialize()
                {
                    ItemName = Utility.Normalize(ItemName);
                    DropAttribute = Utility.Normalize(DropAttribute);
                }
            }
            public class CommonDrop
            {
                [XmlElement("common_drop")]
                public string CommonDropName;
                [XmlElement("common_drop_adjustment")]
                public int CommonDropAdjustment;
                [XmlElement("common_drop_group_idx")]
                public byte CommonDropGroupIdx;
                public void PostDeserialize()
                {
                    CommonDropName = Utility.Normalize(CommonDropName);
                }
            }
        }
    }
}
