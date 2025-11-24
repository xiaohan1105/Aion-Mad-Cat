using ServerFilesGenerator.Models.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace ServerFilesGenerator.Models.Server.Items
{
    [XmlRoot("item_templates")]
    public class ServerItems
    {
        [XmlElement("item_template")]
        public List<ServerItemTemplate> ItemTemplates { get; set; }
    }
    public class ServerItemTemplate
    {
        [XmlAttribute("id")]
        public uint ItemId { get; set; }
        [XmlAttribute("name")]
        public string Name { get; set; }
        [XmlAttribute("desc")]
        public string Description { get; set; }
        [XmlAttribute("level")]
        public byte Level;
        [XmlAttribute("mask")]
        public ushort Mask;
        [XmlAttribute("high_deva")]
        public bool HighDeva;
        public bool HighDevaSpecified { get => HighDeva; }
        [XmlAttribute("max_stack_count")]
        public int MaxStackCount;
        public bool MaxStackCountSpecified { get => MaxStackCount != 1 && MaxStackCount != 0; }
        [XmlElement("features")]
        public Propertie Propertie;
        [XmlElement("item_stats")]
        public ItemStats ItemStats;
        public bool ItemStatsSpecified { get => ItemStats.IsValid(); }
    }
    public class Propertie
    {
        [XmlAttribute("weapon_type")]
        public WeaponType WeaponType = WeaponType.NoWeapon;
        public bool WeaponTypeSpecified { get => WeaponType != WeaponType.NoWeapon; }
        [XmlAttribute("armor_type")]
        public ArmorType ArmorType = ArmorType.NoArmor;
        public bool ArmorTypeSpecified { get => ArmorType != ArmorType.NoArmor; }
        [XmlAttribute("attack_type")]
        public AttackType AttackType = AttackType.Physical;
        [XmlElement("bonus_apply")]
        public BonusApplyCondition BonusApplyCondition;
        public bool BonusApplyConditionSpecified { get => BonusApplyCondition != BonusApplyCondition.None; }
        [XmlAttribute("item_type")]
        public ItemType ItemType;
        public bool ItemTypeSpecified { get => ItemType != ItemType.Normal; }
        [XmlAttribute("quality")]
        public ItemQuality Quality;
        [XmlAttribute("equipment_slots")]
        public EquipmentSlot EquipmentSlot = EquipmentSlot.None;
        public bool EquipmentSlotSpecified { get => EquipmentSlot != EquipmentSlot.None; }

        [XmlElement("level_restricts")]
        public LevelRestricts LevelRestrict;

        [XmlElement("prices")]
        public ItemPrice Price;
    }
    public class ItemStats
    {
        [XmlElement("basic_stats")]
        public BasicStat BasicStat;
        public bool BasicStatSpecified { get => BasicStat.IsValid(); }
        [XmlElement("bonus_attr")]
        public BonusAttr BonusAttr;
        public bool BonusAttrSpecified { get => BonusAttr.Bonus.Count > 0; }
        internal bool IsValid()
        {
            return BasicStat.IsValid() || BonusAttr.Bonus.Count > 0;
        }
    }
    public class ItemPrice
    {
        [XmlElement("price")]
        public long Price;
        public bool PriceSpecified { get => Price != 0; }
        [XmlElement("luna_price")]
        public long LunaPrice;
        public bool LunaPriceSpecified { get => LunaPrice != 0; }
        [XmlElement("abyss_point")]
        public long PriceAbyss;
        public bool PriceAbyssSpecified { get => PriceAbyss != 0; }
    }
    public class BasicStat
    {
        [XmlAttribute("attack_delay")]
        public short AttackDelay;
        public bool AttackDelaySpecified { get => AttackDelay != 0; }
        [XmlAttribute("attack_range")]
        public float AttackRange;
        public bool AttackRangeSpecified { get => AttackRange != 0; }
        [XmlAttribute("hit_count")]
        public byte HitCount;
        public bool HitCountSpecified { get => HitCount != 0; }
        [XmlAttribute("min_damage")]
        public short DamageMin;
        public bool DamageMinSpecified { get => DamageMin != 0; }
        [XmlAttribute("max_damage")]
        public short DamageMax;
        public bool DamageMaxSpecified { get => DamageMax != 0; }

        [XmlElement("str")]
        public short Strength;
        public bool StrengthSpecified { get => Strength != 0; }
        [XmlElement("agi")]
        public short Agility;
        public bool AgilitySpecified { get => Agility != 0; }
        [XmlElement("kno")]
        public short Knowledge;
        public bool KnowledgeSpecified { get => Knowledge != 0; }
        [XmlElement("hit_accuracy")]
        public short PhysicalAccuracy;
        public bool PhysicalAccuracySpecified { get => PhysicalAccuracy != 0; }
        [XmlElement("critical")]
        public short PhysicalCritical;
        public bool PhysicalCriticalSpecified { get => PhysicalCritical != 0; }
        [XmlElement("parry")]
        public short Parry;
        public bool ParrySpecified { get => Parry != 0; }
        [XmlElement("magical_skill_boost")]
        public short MagicalSkillBoost;
        public bool MagicalSkillBoostSpecified { get => MagicalSkillBoost != 0; }
        [XmlElement("magical_hit_accuracy")]
        public short MagicalAccuracy;
        public bool MagicalAccuracySpecified { get => MagicalAccuracy != 0; }
        [XmlElement("magical_skill_boost_resist")]
        public short MagicalSkillBoostResist;
        public bool MagicalSkillBoostResistSpecified { get => MagicalSkillBoostResist != 0; }
        [XmlElement("dodge")]
        public short Dodge;
        public bool DodgeSpecified { get => Dodge != 0; }
        [XmlElement("magical_resist")]
        public short MagicalResist;
        public bool MagicalResistSpecified { get => MagicalResist != 0; }
        [XmlElement("physical_defend")]
        public short PhysicalDefend;
        public bool PhysicalDefendSpecified { get => PhysicalDefend != 0; }
        [XmlElement("magical_defend")]
        public short MagicalDefend;
        public bool MagicalDefendSpecified { get => MagicalDefend != 0; }
        [XmlElement("max_hp")]
        public short MaxHp;
        public bool MaxHpSpecified { get => MaxHp != 0; }
        [XmlElement("block")]
        public short Block;
        public bool BlockSpecified { get => Block != 0; }
        [XmlAttribute("damage_reduce")]
        public short DamageReduce;
        public bool DamageReduceSpecified { get => DamageReduce != 0; }
        [XmlAttribute("reduce_max")]
        public short ReduceMax;
        public bool ReduceMaxSpecified { get => ReduceMax != 0; }
        [XmlElement("physical_critical_reduce_rate")]
        public short PhysicalCriticalReduceRate;
        public bool PhysicalCriticalReduceRateSpecified { get => PhysicalCriticalReduceRate != 0; }

        internal bool IsValid()
        {
            foreach (var field in this.GetType().GetFields())
            {
                var value = field.GetValue(this);
                if (value is Int16 && (Int16)value != 0) return true;
                if (value is float && (float)value != 0) return true;
                if (value is Byte && (Byte)value != 0) return true;
            }
            return false;
        }
    }
    public class BonusAttr
    {
        [XmlElement("bonus")]
        public List<Bonus> Bonus;
    }
    public class Bonus
    {
        [XmlAttribute("name")]
        public Stat Name { get; set; }
        [XmlText]
        public int Value { get; set; }
        [XmlAttribute("percent")]
        public bool Percent { get; set; }
        public bool PercentSpecified { get => Percent; }
    }
    public class LevelRestricts
    {
        [XmlElement("level_restrict")]
        public List<LevelRestrict> LevelRestrict { get; set; }
    }
    public class LevelRestrict
    {
        [XmlAttribute("class")]
        public PlayerCharacterClass PlayerClass { get; set; }
        [XmlAttribute("min")]
        public byte MinLvl { get; set; }
        [XmlAttribute("max")]
        public byte MaxLvl { get; set; }
        public bool MaxLvlSpecified { get => MaxLvl != 0; }
    }
}
