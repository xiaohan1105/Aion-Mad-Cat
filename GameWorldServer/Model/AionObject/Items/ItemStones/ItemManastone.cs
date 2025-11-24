using GameWorldServer.Database.Model;
using GameWorldServer.Model.AionObject.Items.ItemStones.Enums;
using GameWorldServer.Model.AionObject.Items.Templates;
using GameWorldServer.Model.Stats.Enums;
using GameWorldServer.Model.Stats.Functions;
using System;

namespace GameWorldServer.Model.AionObject.Items.ItemStones
{
    public class ItemManastone : ItemStoneObject
    {
        public ItemManastone(DBItemStone dBItemStone) : base(dBItemStone)
        {
        }

        public ItemManastone(ItemObject owner, ItemTemplate template, byte slot) : base(owner, template, ItemStoneType.Manastone, slot)
        {
        }

        protected override void CalcFunctions()
        {
            base.CalcFunctions();
            if (m_template.StatEnchantType1 != null) m_functions.Add(GetFunction(m_template.StatEnchantType1, m_template.StatEnchantValue1));
            if (m_template.StatEnchantType2 != null) m_functions.Add(GetFunction(m_template.StatEnchantType2, m_template.StatEnchantValue2));
            if (m_template.StatEnchantType3 != null) m_functions.Add(GetFunction(m_template.StatEnchantType3, m_template.StatEnchantValue3));
            if (m_template.StatEnchantType4 != null) m_functions.Add(GetFunction(m_template.StatEnchantType4, m_template.StatEnchantValue4));
            if (m_template.StatEnchantType5 != null) m_functions.Add(GetFunction(m_template.StatEnchantType5, m_template.StatEnchantValue5));
        }
        private AStatFunction GetFunction(string name, short value)
        {
            return new StatAddFunction(Enum.Parse<StatType>(name, true), value, true);
        }
    }
}
