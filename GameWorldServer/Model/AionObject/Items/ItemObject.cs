using Common.Models.Colors;
using Common.Models.Enums;
using GameWorldServer.Data;
using GameWorldServer.Database.Model;
using GameWorldServer.Model.AionObject.Items.Enums;
using GameWorldServer.Model.AionObject.Items.ItemStones;
using GameWorldServer.Model.AionObject.Items.Services;
using GameWorldServer.Model.AionObject.Items.Templates;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Skills.Services;
using GameWorldServer.Model.Stats;
using GameWorldServer.Model.Stats.Enums;
using GameWorldServer.Model.Stats.Functions;
using GameWorldServer.Model.Stats.Functions.Enchantment;
using GameWorldServer.Network.Aion.Server;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace GameWorldServer.Model.AionObject.Items
{
    public class ItemObject : AAionObject, IStatOwner, IComparable<ItemObject>
    {

        #region Variables
        protected DBItem m_dBItem;
        protected Dictionary<EnchantmentStatType, DBItemEnchantmentRandomRange> m_dBItemEnchantmentRandomRanges;
        protected ItemTemplate m_template;
        protected ItemTemplate m_modelTemplate;
        protected ItemTemplate m_compoundTemplate;
        protected List<AStatFunction> m_bonusStats;
        protected List<AStatFunction> m_compoundBonusStats;
        protected EnchantmentBonus m_enchantmentBonus;
        protected ItemManastone[] m_manastones;
        protected ItemManastone[] m_compoundManastones;
        protected ItemGodstone m_godstone;
        protected ItemIdianstone m_idianstone;
        protected int[] m_enchantSkills;
        protected int[] m_enchantSkillsRemove;
        protected DateTime m_endCastTime;
        private bool m_enhantenting;
        protected ConcurrentDictionary<int, object> m_variables;

        public bool Enchantmenting { get => m_enhantenting; set => m_enhantenting = value; }

        #endregion
        #region Properties
        public DBItem DBItem => m_dBItem;
        public Dictionary<EnchantmentStatType, DBItemEnchantmentRandomRange> DBItemEnchantmentRandomRanges => m_dBItemEnchantmentRandomRanges;
        public ItemTemplate Template => m_template;
        public ItemTemplate ModelTemplate => m_modelTemplate;
        public ItemTemplate CompoundTemplate => m_compoundTemplate;
        public IEnumerable<AStatFunction> BonusStats => m_bonusStats;
        public DateTime EndCastTime => m_endCastTime;
        public int AccountId { get => m_dBItem.AccountId; set => m_dBItem.AccountId = value; }
        public uint? GuildId { get => m_dBItem.GuildId; set => m_dBItem.GuildId = value; }
        public int TemplateId => m_dBItem.TemplateId;
        public int ModelId 
        { 
            get => m_dBItem.ModelId; 
            set 
            {
                if (!DataManager.Instance.ItemTemplates.Contains(value))
                    value = TemplateId;

                m_dBItem.ModelId = value;
                m_modelTemplate = DataManager.Instance.ItemTemplates[value];
            }
        }
        public long Count { get => m_dBItem.Count; set => m_dBItem.Count = value; }
        public ColorRGBA Color { get => (ColorRGBA)m_dBItem.Color; set => m_dBItem.Color = (int)value; }
        public bool Dyed => m_dBItem.Color.HasValue;
        public DateTime? ColorExpires { get => m_dBItem.ColorExpires; set => m_dBItem.ColorExpires = value; }
        public string CreatorName => m_dBItem.CreatorName == null ? string.Empty : m_dBItem.CreatorName;
        public DateTime? ExpireTime { get => m_dBItem.ExpireTime; set => m_dBItem.ExpireTime = value; }
        public bool SoulBound { get => m_dBItem.SoulBound; set => m_dBItem.SoulBound = value; }
        public EquipmentSlot EquipSlot { get => m_dBItem.EquipSlot; set => m_dBItem.EquipSlot = value; }
        public bool Equiped => EquipSlot != EquipmentSlot.None;
        public short Slot { get => m_dBItem.Slot; set => m_dBItem.Slot = value; }
        public StorageType StorageType { get => m_dBItem.StorageType; set => m_dBItem.StorageType = value; }
        public byte EnchantLevel { get => m_dBItem.EnchantLevel; set => m_dBItem.EnchantLevel = value; }
        public byte AuthorizeLevel { get => m_dBItem.AuthorizeLevel; set => m_dBItem.AuthorizeLevel = value; }
        public byte MaxEnchantBonus { get => m_dBItem.MaxEnchantBonus; set => m_dBItem.MaxEnchantBonus = value; }
        public byte OptionSlotBonus { get => m_dBItem.OptionSlotBonus; set => m_dBItem.OptionSlotBonus = value; }
        public byte CompoundOptionSlotBonus { get => m_dBItem.CompoundOptionSlotBonus; set => m_dBItem.CompoundOptionSlotBonus = value; }
        public byte OptionSlotValue => (byte)(OptionSlotBonus + m_template.OptionSlotValue);
        public byte CompoundOptionSlotValue => (byte)(CompoundOptionSlotBonus + m_compoundTemplate?.OptionSlotValue ?? 0);
        public bool IsStackCountFull => Count >= m_template.MaxStackCount;
        public bool HasCompound => m_compoundTemplate != null;
        public byte AllManastoneCount => (byte)(m_manastones.Count(m => m != null) + (HasCompound ? m_compoundManastones.Count(m => m != null) : 0));
        public byte ManastoneCount => (byte)(m_manastones.Count(m => m != null));
        public byte CompoundManastoneCount => (byte)(HasCompound ? m_compoundManastones.Count(m => m != null) : 0);
        public bool HasEnchantSkills => m_enchantSkills != null && m_enchantSkills.Any(s => s != 0);
        public int[] ExceedSkills => m_enchantSkills;
        public int EnchantSkillBoostId => m_dBItem.EnchantSkillBoost.HasValue ? m_dBItem.EnchantSkillBoost.Value : 0;
        public byte EnchantSkillBoostLvl => m_dBItem.EnchantSkillBoostLvl;
        public byte ReductLevel => m_dBItem.ReductLevel;
        public IEnumerable<ItemManastone> Manastones => m_manastones;
        public IEnumerable<ItemManastone> CompoundManastones => m_compoundManastones;
        public byte LookupFreeManastoneSlot 
        { 
            get 
            {
                for (byte i = 0; i < m_manastones.Length; i++) if (m_manastones[i] == null) return i;
                return byte.MaxValue;
            } 
        }
        public byte LookupFreeCompoundManastoneSlot 
        { 
            get 
            {
                for (byte i = 0; i < m_compoundManastones.Length; i++) if (m_compoundManastones[i] == null) return i;
                return byte.MaxValue;
            } 
        }
        public ItemGodstone Godstone { get => m_godstone; set => m_godstone = value; }
        public ItemIdianstone Idianstone { get => m_idianstone; set => m_idianstone = value; }
        public override string Name => m_template?.Name ?? string.Empty;
        public IEnumerable<AEnchantmentFunction> EnchantmentBonuses => m_enchantmentBonus?.StatFunctions ?? new List<AEnchantmentFunction>();
        public IEnumerable<AStatFunction> AllBonuses
        {
            get
            {
                if (Template.EquipmentSlots == EquipmentSlot.Plume || Template.EquipmentSlots == EquipmentSlot.Bracelet) return m_bonusStats;
                var allBonus = new List<AStatFunction>();
                AStatFunction bonusTmp;
                foreach (var bonus in m_bonusStats)
                {
                    bonusTmp = m_enchantmentBonus?.StatFunctions.FirstOrDefault(b => b.StatName == bonus.StatName && b.IsBonuse == bonus.IsBonuse && b.IsPercent == bonus.IsPercent) ?? null;
                    
                    if (bonusTmp != null)
                        bonusTmp = (AStatFunction)Activator.CreateInstance(bonusTmp.GetType(), ((AEnchantmentFunction)bonusTmp).EnchantmentStatType, bonusTmp.Value + bonus.Value, bonusTmp.IsBonuse, false);
                    else if (bonus.IsBonuse)
                        bonusTmp = (AStatFunction)Activator.CreateInstance(bonus.GetType(), bonus.StatName, bonus.Value, bonus.IsBonuse);

                    if (bonusTmp != null)
                        allBonus.Add(bonusTmp);
                }
                return allBonus;
            }
        }
        public int EffectMask
        {
            get 
            {
                if (m_template.IsWeapon)
                {
                    return EnchantLevel == 15 ? 2 : EnchantLevel >= 20 ? 4 : 0;
                }
                if (m_template.Authorizenable)
                {
                    if (m_template.IsPlume)
                    {
                        float authorize = AuthorizeLevel / 5f;
                        authorize = authorize > 2.0f ? 2.0f : authorize;
                        return AuthorizeLevel >= 5 ? (int)authorize << 3 : 0;
                    }
                    else if (m_template.IsBracelet)
                    {
                        return AuthorizeLevel < 5 ? 32 : AuthorizeLevel >= 5 && AuthorizeLevel < 10 ? 64 : 128;
                    }
                    else return AuthorizeLevel >= 5 ? 2 : 0;
                }
                return 0;
            } 
        }
        #endregion
        public ItemObject(DBItem dBItem) : base(dBItem.ObjectId)
        {
            m_dBItem = dBItem;
            m_template = DataManager.Instance.ItemTemplates[m_dBItem.TemplateId];
            m_modelTemplate = DataManager.Instance.ItemTemplates[m_dBItem.ModelId];
            if (dBItem.CompoundId.HasValue)
            {
                m_compoundTemplate = DataManager.Instance.ItemTemplates[m_dBItem.CompoundId.Value];
                m_compoundManastones = new ItemManastone[CompoundOptionSlotValue];
            }

            m_dBItemEnchantmentRandomRanges = new Dictionary<EnchantmentStatType, DBItemEnchantmentRandomRange>();

            m_manastones = new ItemManastone[OptionSlotValue];
            CalculateBonus();

            m_variables = new ConcurrentDictionary<int, object>();
        }

        public ItemObject(uint objectId, uint playerId, ItemTemplate template, long count = 1, StorageType location = StorageType.Cube, string creatorName = null, byte enchantmentLvl = 0, short slot = -1) : base(objectId)
        {
            m_template = template;
            m_modelTemplate = template;
            m_dBItem = new DBItem(objectId, playerId, template.Id);
            m_dBItem.Count = count;
            m_dBItem.StorageType = location;
            m_dBItem.Slot = slot;
            m_dBItem.CreatorName = creatorName;

            if (m_template.Authorizenable)
                m_dBItem.AuthorizeLevel = enchantmentLvl;
            if (m_template.Enchantable)
                m_dBItem.EnchantLevel = enchantmentLvl;

            m_dBItemEnchantmentRandomRanges = new Dictionary<EnchantmentStatType, DBItemEnchantmentRandomRange>();

            m_manastones = new ItemManastone[OptionSlotValue];
            CalculateBonus();

            m_variables = new ConcurrentDictionary<int, object>();
        }

        public void CalculateBonus()
        {
            m_bonusStats = new List<AStatFunction>();
            m_compoundBonusStats = new List<AStatFunction>();
            //TODO Reduct, Condits, etc...

            if (m_template.AttackRange != 0) m_bonusStats.Add(new StatAddFunction(StatType.AttackRange, (int)(m_template.AttackRange * 1000f)));
            if (m_template.HitCount != 0) m_bonusStats.Add(new StatAddFunction(StatType.HitCount, m_template.HitCount));
            if (m_template.Str != 0) m_bonusStats.Add(new StatAddFunction(StatType.Str, m_template.Str));
            if (m_template.Agi != 0) m_bonusStats.Add(new StatAddFunction(StatType.Agi, m_template.Agi));
            if (m_template.Kno != 0) m_bonusStats.Add(new StatAddFunction(StatType.Kno, m_template.Kno));
            if (m_template.HitAccuracy != 0) m_bonusStats.Add(new StatAddFunction(StatType.HitAccuracy, m_template.HitAccuracy));
            if (m_template.Critical != 0) m_bonusStats.Add(new StatAddFunction(StatType.Critical, m_template.Critical));
            if (m_template.Parry != 0) m_bonusStats.Add(new StatAddFunction(StatType.Parry, m_template.Parry));
            if (m_template.MagicalSkillBoost != 0) m_bonusStats.Add(new StatAddFunction(StatType.MagicalSkillBoost, m_template.MagicalSkillBoost));
            if (m_template.MagicalHitAccuracy != 0) m_bonusStats.Add(new StatAddFunction(StatType.MagicalHitAccuracy, m_template.MagicalHitAccuracy));
            if (m_template.MagicalSkillBoostResist != 0) m_bonusStats.Add(new StatAddFunction(StatType.MagicalSkillBoostResist, m_template.MagicalSkillBoostResist));
            if (m_template.Dodge != 0) m_bonusStats.Add(new StatAddFunction(StatType.Dodge, m_template.Dodge));
            if (m_template.MagicalResist != 0) m_bonusStats.Add(new StatAddFunction(StatType.MagicalResist, m_template.MagicalResist));
            if (m_template.PhysicalDefend != 0) m_bonusStats.Add(new StatAddFunction(StatType.PhysicalDefend, m_template.PhysicalDefend));
            if (m_template.MagicalDefend != 0) m_bonusStats.Add(new StatAddFunction(StatType.MagicalDefend, m_template.MagicalDefend));
            if (m_template.MaxHp != 0) m_bonusStats.Add(new StatAddFunction(StatType.MaxHp, m_template.MaxHp));
            if (m_template.Block != 0) m_bonusStats.Add(new StatAddFunction(StatType.Block, m_template.Block));
            if (m_template.PhysicalCriticalReduceRate != 0) m_bonusStats.Add(new StatAddFunction(StatType.PhysicalCriticalReduceRate, m_template.PhysicalCriticalReduceRate));

            foreach (var bonus in m_template.Bonuses)
            {
                if (bonus.Percent)
                {
                    m_bonusStats.Add(new StatPercentFunction(bonus.Name, bonus.Value, true));
                }
                else
                {
                    m_bonusStats.Add(new StatAddFunction(bonus.Name, bonus.Value, true));
                }
            }
            if (m_compoundTemplate != null)
            {
                if (m_compoundTemplate.MagicalSkillBoost != 0) m_compoundBonusStats.Add(new StatAddFunction(StatType.MagicalSkillBoost, m_compoundTemplate.MagicalSkillBoost / 10));

                foreach (var bonus in m_compoundTemplate.Bonuses)
                {
                    if (bonus.Name.IsSpeed())
                    {
                        var speed = m_bonusStats.FirstOrDefault(b => b.StatName == bonus.Name);

                        if (speed.Value < bonus.Value)
                            m_bonusStats.RemoveAll(b => b.StatName == speed.StatName);
                        else continue;
                    }
                    if (bonus.Percent)
                    {
                        m_compoundBonusStats.Add(new StatPercentFunction(bonus.Name, bonus.Value, true));
                    }
                    else
                    {
                        m_compoundBonusStats.Add(new StatAddFunction(bonus.Name, bonus.Value, true));
                    }
                }
            }
            if (m_template.EnchantSkillSetName != null)
            {
                m_enchantSkills = new int[3];
                m_enchantSkillsRemove = new int[3];
            }
        }
        public void CalculateEnchanment()
        {
            m_enchantmentBonus = ItemEnchantmentService.CalcEnchantmentBonus(this);
            m_enchantSkills = ItemEnchantmentService.CalcEnchantmentSkills(this, out m_enchantSkillsRemove);

            if (!m_dBItem.EnchantSkillBoost.HasValue)
            {
                int enchantSkillBoostId; byte enchantSkillBoostLvl;
                ItemEnchantmentService.CalcEnchantmentSkillBonus(this, out enchantSkillBoostId, out enchantSkillBoostLvl);
                if (enchantSkillBoostId != 0)
                {
                    m_dBItem.EnchantSkillBoost = enchantSkillBoostId;
                    m_dBItem.EnchantSkillBoostLvl = enchantSkillBoostLvl;
                }
            }
        }
        public bool ValidEquip(PlayerObject player)
        {
            return ValidEquip(player, out _);
        }
        public bool ValidEquip(PlayerObject player, out List<SP_SystemMessage> errorMessages)
        {
            errorMessages = new List<SP_SystemMessage>();
            bool result = true;
            if(player.Level < m_template.GetMinRestrictsLvl(player.PlayerClass) && !m_template.ItemHighdeva)
            {
                result = false;
                errorMessages.Add(SP_SystemMessage.STR_CANNOT_USE_ITEM_TOO_LOW_LEVEL_MUST_BE_THIS_LEVEL(m_template.Description.AionId, m_template.GetMinRestrictsLvl(player.PlayerClass)));
            }
            if (player.Level > m_template.GetMaxRestrictsLvl(player.PlayerClass))
            {
                result = false;
                errorMessages.Add(SP_SystemMessage.STR_CANNOT_USE_ITEM_TOO_HIGH_LEVEL(m_template.GetMaxRestrictsLvl(player.PlayerClass), m_template.Description.AionId));
            }
            if (player.Gender != m_template.GenderPermitted && m_template.GenderPermitted != Gender.All)
            {
                result = false;
                errorMessages.Add(SP_SystemMessage.STR_CANNOT_USE_ITEM_INVALID_GENDER);
            }
            if (player.AbyssRank.Rank < m_template.RecommendRank)
            {
                result = false;
                errorMessages.Add(SP_SystemMessage.STR_CANNOT_USE_ITEM_INVALID_RANK((int)m_template.RecommendRank));
            }
            return result;
        }
        public bool ValidBuy(PlayerObject player)
        {
            if (player.AbyssRank.Rank < m_template.PurchableRankMin)
                return false;
            return true;
        }
        public bool ValidUseable(PlayerObject player)
        {
            if (player.AbyssRank.Rank < m_template.UsableRankMin || player.AbyssRank.Rank > m_template.UsableRankMax) return false;
            if (player.Level < m_template.GetMinRestrictsLvl(player.PlayerClass) && !m_template.ItemHighdeva) return false;
            if (player.Level > m_template.GetMaxRestrictsLvl(player.PlayerClass)) return false;
            if (player.Gender != m_template.GenderPermitted && m_template.GenderPermitted != Gender.All) return false;
            if (player.AbyssRank.Rank < m_template.RecommendRank) return false;

            return true;
        }
        public void ApplyBonus(PlayerObject player, bool init = false)
        {
            switch (m_template.BonusApply)
            {
                case BonusApply.OnEquip:
                EquipBonus:
                    if (Equiped)
                    {
                        ApplyStatBonuses(player);
                        ApplyEnchantBonuses(player, init);
                        ApplyManastones(player);
                        ApplyGodstone(player);
                        ApplyIdianstone(player);
                    }
                    break;
                case BonusApply.OnInventory:
                    if (StorageType == StorageType.Cube)
                    {
                        ApplyStatBonuses(player);
                        ApplyEnchantBonuses(player);
                        ApplyManastones(player);
                        ApplyGodstone(player);
                        ApplyIdianstone(player);
                    }
                    break;
                default:
                    if (m_template.EquipmentSlots != EquipmentSlot.None)
                    {
                        goto EquipBonus;
                    }
                    break;
            }
        }
        public void UnapplyBonus(PlayerObject player)
        {
            switch (m_template.BonusApply)
            {
                case BonusApply.OnEquip:
                EquipBonus:
                    if (!Equiped)
                    {
                        UnapplyStatBonuses(player);
                        UnapplyEnchantBonuses(player);
                        UnapplyManastones(player);
                        UnapplyGodstone(player);
                        UnapplyIdianstone(player);
                    }
                    break;
                case BonusApply.OnInventory:
                    if (StorageType == StorageType.Cube)
                    {
                        UnapplyStatBonuses(player);
                        UnapplyEnchantBonuses(player);
                        UnapplyManastones(player);
                        UnapplyGodstone(player);
                        UnapplyIdianstone(player);
                    }
                    break;
                default:
                    if (m_template.EquipmentSlots != EquipmentSlot.None)
                    {
                        goto EquipBonus;
                    }
                    break;
            }
        }
        public void RemoveBonus(PlayerObject player)
        {
            player.CreatureStats.RemoveStat(this);
        }
        public int CompareTo([AllowNull] ItemObject other)
        {
            return Slot.CompareTo(other.Slot);
        }
        
        void ApplyStatBonuses(PlayerObject player)
        {
            player.PlayerStats.AddInitStat(this, m_bonusStats.Concat(m_compoundBonusStats));
        }

        public void ApplyEnchantBonuses(PlayerObject player, bool init = false)
        {
            m_enchantmentBonus?.ApplyBonus(ref player);
            if (init) return;
            if (HasEnchantSkills)
            {
                if (Array.Exists(m_enchantSkillsRemove, s => s != 0))
                {
                    foreach (var skillId in m_enchantSkillsRemove)
                    {
                        SkillService.RemoveSkill(player, skillId);
                    }
                    Array.ForEach(m_enchantSkillsRemove, s => s = 0);
                }
                foreach (var skillId in m_enchantSkills)
                {
                    SkillService.AddNewItemSkill(player, this, skillId);
                }
            }
            if (m_modelTemplate.SkinSkill != null)
            {
                SkillService.AddNewSkill(player, m_modelTemplate.SkinSkill, 1, true);
            }
            if (EnchantSkillBoostId != 0)
            {
                SkillService.UpdateSkillsBonusLvl(player, EnchantSkillBoostId, EnchantSkillBoostLvl);
            }
        }

        public void ApplyManastones(PlayerObject player)
        {
            switch (m_template.BonusApply)
            {
                case BonusApply.OnEquip:
                    if (Equiped)
                    {
                        foreach (var stone in m_manastones)
                        {
                            if (stone != null) player.CreatureStats.AddStat(stone, stone.Functions);
                        }
                        if (m_compoundManastones != null)
                        {
                            foreach (var stone in m_compoundManastones)
                            {
                                if (stone != null) player.CreatureStats.AddStat(stone, stone.Functions);
                            }
                        }
                    }
                    break;
                case BonusApply.OnInventory:
                    if (StorageType == StorageType.Cube)
                    {
                        foreach (var stone in m_manastones)
                        {
                            if (stone != null) player.CreatureStats.AddStat(stone, stone.Functions);
                        }
                        if (m_compoundManastones != null)
                        {
                            foreach (var stone in m_compoundManastones)
                            {
                                if (stone != null) player.CreatureStats.AddStat(stone, stone.Functions);
                            }
                        }
                    }
                    break;
            }
        }

        public void ApplyGodstone(PlayerObject player)
        {
            m_godstone?.ApplyEffect(player);
        }
        public void ApplyIdianstone(PlayerObject player)
        {
            m_idianstone?.ApplyEffect(player);
        }

        void UnapplyStatBonuses(PlayerObject player)
        {
            player.CreatureStats.RemoveStat(this);
        }

        public void UnapplyEnchantBonuses(PlayerObject player)
        {
            m_enchantmentBonus?.UnapplyBonus(ref player);
            if (Enchantmenting) return;
            if (HasEnchantSkills)
            {
                foreach (var skillId in m_enchantSkills)
                {
                    SkillService.RemoveSkill(player, skillId);
                }
            }
            if (EnchantSkillBoostId != 0)
            {
                SkillService.UpdateSkillsBonusLvl(player, EnchantSkillBoostId, -EnchantSkillBoostLvl);
            }
        }

        public void UnapplyManastones(PlayerObject player)
        {
            foreach (var stone in m_manastones)
            {
                if (stone != null) player.CreatureStats.RemoveStat(stone);
            }
            if (m_compoundManastones != null)
            {
                foreach (var stone in m_compoundManastones)
                {
                    if (stone != null) player.CreatureStats.RemoveStat(stone);
                }
            }
        }

        public void UnapplyGodstone(PlayerObject player)
        {
            m_godstone?.UnapplyEffect(player);
        }
        public void UnapplyIdianstone(PlayerObject player)
        {
            m_idianstone?.UnapplyEffect(player);
        }
        public void SetManastone([AllowNull] ItemManastone itemManastone, byte slot)
        {
            if (m_manastones.Length > slot)
            {
                itemManastone.SetOwner(this);
                m_manastones[slot] = itemManastone;
            }
        }  
        public void SetCompoundManastone([AllowNull] ItemManastone itemManastone, byte slot)
        {
            if (m_compoundManastones.Length > slot)
            {
                itemManastone.SetOwner(this);
                m_compoundManastones[slot] = itemManastone;
            }
        }
        public void SetCompoundItem(ItemObject compoundItem)
        {
            m_dBItem.CompoundId = compoundItem.TemplateId;
            m_compoundTemplate = compoundItem.Template;

            m_dBItem.CompoundOptionSlotBonus = compoundItem.OptionSlotBonus;

            m_compoundManastones = new ItemManastone[CompoundOptionSlotValue];

            var stones = compoundItem.Manastones;
            int i = 0;
            foreach (var stone in stones)
            {
                stone?.SetOwner(this);
                m_compoundManastones[i++] = stone;
            }
        }
        public void SetVar(int index, object value) => m_variables.AddOrUpdate(index, value, (a, b) => value);
        public object GetVar(int index) => m_variables.ContainsKey(index) ? m_variables[index] : null;
        public override string ToString()
        {
            return $"ObjectId: {ObjectId} Name: {Name} TemplateId: {TemplateId}";
        }
    }
}
