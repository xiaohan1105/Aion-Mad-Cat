using Common.Database;
using Common.Database.Attributes;
using Common.Database.Enums;
using GameWorldServer.Model.Stats.Enums;
using System.Collections.Generic;
using System.Linq;

namespace GameWorldServer.Database.Model
{
    [DbTable("enchantment_random_ranges")]
    public class DBItemEnchantmentRandomRange : DbData
    {
        uint m_ownerItemObjectId;
        EnchantmentStatType m_statType;
        string m_randomRanges;
        Dictionary<byte, EnchantmentRandomRange> m_randomValues;

        [DbPrimaryKey]
        [DbForeignKey(typeof(DBItem), "object_id", ForeignKeyType.OnDeleteCascade, ForeignKeyType.OnUpdateCascade)]
        [DbColumn("owner_item_object_id")]
        public uint OwnerItemObjectId { get => m_ownerItemObjectId; set { m_ownerItemObjectId = value; OnPropertyChanged(); } }
        [DbPrimaryKey]
        [DbColumn("enchantment_stat_type")]
        [DbDefaultValue(0)]
        public EnchantmentStatType StatType { get => m_statType; set { m_statType = value; OnPropertyChanged(); } }
        [DbColumn("random_ranges")]
        [DbDefaultValue(null)]
        public string RandomRanges { get => m_randomRanges; set { m_randomRanges = value; Initialize(); OnPropertyChanged(); } }

        public DBItemEnchantmentRandomRange() : base()
        {
        }

        public DBItemEnchantmentRandomRange(uint ownerItemObjectId, EnchantmentStatType statType) : base()
        {
            m_ownerItemObjectId = ownerItemObjectId;
            m_statType = statType;
            Initialize();
        }
        public void Initialize()
        {
            m_randomValues = new Dictionary<byte, EnchantmentRandomRange>();
            string[] splitter, valueSplitter;
            byte lvl;
            if (m_randomRanges != null)
            {
                splitter = m_randomRanges.Split(',');
                foreach (var value in splitter)
                {
                    valueSplitter = value.Split(':');
                    lvl = byte.Parse(valueSplitter[0]);
                    m_randomValues.Add(lvl, new EnchantmentRandomRange(m_statType, lvl, int.Parse(valueSplitter[1])));
                }
            }
        }
        public int Value => m_randomValues.Sum(r => r.Value.Value);
        public int GetValue(byte lvl) => m_randomValues.ContainsKey(lvl) ? m_randomValues[lvl].Value : 0;
        public void SetValue(byte lvl, int value)
        {
            if (!m_randomValues.ContainsKey(lvl))
                m_randomValues.Add(lvl, new EnchantmentRandomRange(m_statType, lvl, value));
            else
                m_randomValues[lvl].Value = value;

            m_randomRanges = CreateRawString(m_randomValues.Values);
            OnPropertyChanged("RandomRanges");
        }
        public void SetValues(IEnumerable<EnchantmentRandomRange> randomRanges)
        {
            m_randomValues = randomRanges.ToDictionary(r => r.Level);
            m_randomRanges = CreateRawString(randomRanges);
            OnPropertyChanged("RandomRanges");
        }

        public static string CreateRawString(IEnumerable<EnchantmentRandomRange> randomRanges) => string.Join(',', randomRanges);
    }
    public class EnchantmentRandomRange
    {
        public EnchantmentStatType StatType;
        public byte Level;
        public int Value;

        public EnchantmentRandomRange(EnchantmentStatType statType, byte level, int value)
        {
            StatType = statType;
            Level = level;
            Value = value;
        }

        public override string ToString()
        {
            return $"{Level}:{Value}";
        }
    }
}
