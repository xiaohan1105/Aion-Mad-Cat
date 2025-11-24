using GameWorldServer.Model.AionObject.Items.Templates;
using GameWorldServer.Model.Broker.Enums;

namespace GameWorldServer.Model.Broker.Filters
{
    public class ConsumablesItemFilter : ABrokerItemFilter
    {
        public override bool IsMatches(BrokerItemMask mask, ItemTemplate template)
        {
            switch (mask)
            {
                case BrokerItemMask.Other:
                case BrokerItemMask.Consumables:
                    return IsConsumable(template);
                case BrokerItemMask.ConsumablesFood:
                    return IsFood(template);
                case BrokerItemMask.ConsumablesPotion:
                    return IsPotion(template);
                case BrokerItemMask.ConsumablesScroll:
                    return IsScroll(template);
                case BrokerItemMask.ConsumablesModify:
                    return IsModify(template);
                case BrokerItemMask.ConsumablesModifyDye:
                    return IsDye(template);
                case BrokerItemMask.ConsumablesModifyPaint:
                    return IsPaint(template);
                case BrokerItemMask.ConsumablesModifyEnchanmentStone:
                    return IsEnchanmentStone(template);
                case BrokerItemMask.ConsumablesModifyManastone:
                    return IsManastone(template);
                case BrokerItemMask.ConsumablesModifyGodstone:
                    return IsGodstone(template);
                case BrokerItemMask.ConsumablesModifyTempering:
                    return IsTempering(template);
                case BrokerItemMask.ConsumablesModifySacredWater:
                    return IsSacredWater(template);
                case BrokerItemMask.ConsumablesModifyIdian:
                    return IsIdian(template);
                case BrokerItemMask.ConsumablesModifyOther:
                    return IsModifyOther(template);
                case BrokerItemMask.ConsumablesOther:
                    return IsConsumableOther(template);
                default:
                    return (int)mask == template.Id / 100000;
                    ///1600 Food
                    ///1610 Resurrect
                    ///1620 Potion
                    ///1630 Arrows
                    ///1640 Scroll
                    ///1650 Extractors
                    ///16600 Enchantment 1L - 190L
                    ///16601 Glowing Enchantment
                    ///16602 New Enchantment item
                    ///166022 New Noble Enchantment item
                    ///16603 Tempering
                    ///16604 Sacred Water
                    ///16605 Idian
                    ///1661 Supplements
                    ///16615 Blessed Manastone Socketing Supplements
                    ///1662 Multiple Option Tuning Scroll
                    ///1663 Temporary Test Item
                    ///1670 Manastone
                    ///1680 Godstone
                    ///1681 skin remover, 
                    ///16820 seal item, 16821 unseal, 16822 special unseal
                    ///1683 charge price
                    ///16831 Conditions
                    ///1690 Power Shard
                    ///16910 Dye remover
                    ///16911 Paint remover
                    ///16912 Paint
                    ///16920 Dye
                    ///16922 Cash dye
                    ///16923 Event dye
                    ///16924 Petal
                    ///1693  Unk Abyss
                    ///1694  Material
                    ///1695 Skill - NOT CONS!!!
                    ///16960 Emotions
                    ///16961 Titles
                    ///16962 XpBoost
                    ///16963 extend_cube
                    ///16964 extend_warehouse
                    ///16965 Plastic Surgery Ticket
                    ///16966 Gender Switch Ticket
                    ///16967 change_character_name
                    ///16968 change_legion_name
                    ///16969 Partial Plastic Surgery Item Exchange Coupon
                    ///16980 Hairs
                    ///16981 Face
                    ///16982 Tattoo
                    ///16983 Makeup
                    ///16984 Hair color
                    ///16985 Face color
                    ///16986 Eye color
                    ///16987 Lip color
                    ///16988 Voice
                    ///16989 preset_type
                    ///169945 Titles
            }
        }
        bool IsConsumable(ItemTemplate template)
        {
            var id = template.Id / 100000;
            return (id >= (int)BrokerItemMask.ConsumablesFood && id <= 1694) || (id >= 1696 && id <= 1699);
        }
        bool IsModify(ItemTemplate template)
        {
            var id = template.Id / 100000;
            return id >= 1650 && id <= 1683;
        }
        bool IsFood(ItemTemplate template) => template.Id / 100000 == (int)BrokerItemMask.ConsumablesFood;
        bool IsPotion(ItemTemplate template) => template.Id / 100000 == (int)BrokerItemMask.ConsumablesPotion;
        bool IsScroll(ItemTemplate template) => template.Id / 100000 == 1640;
        bool IsEnchanmentStone(ItemTemplate template) => template.Id / 100000 == (int)BrokerItemMask.ConsumablesModifyEnchanmentStone;
        bool IsManastone(ItemTemplate template) => template.Id / 100000 == (int)BrokerItemMask.ConsumablesModifyManastone;
        bool IsGodstone(ItemTemplate template) => template.Id / 100000 == (int)BrokerItemMask.ConsumablesModifyGodstone;
        bool IsDye(ItemTemplate template) => template.Id / 100000 == 1692;
        bool IsPaint(ItemTemplate template) => template.Id / 10000 == 16912;
        bool IsTempering(ItemTemplate template) => template.Id / 10000 == 16603;
        bool IsSacredWater(ItemTemplate template) => template.Id / 10000 == 16604;
        bool IsIdian(ItemTemplate template) => template.Id / 10000 == 16605;
        bool IsModifyOther(ItemTemplate template) => IsModify(template) && !(
            IsEnchanmentStone(template) || IsManastone(template) ||
            IsGodstone(template) || IsDye(template) ||
            IsPaint(template) || IsTempering(template) ||
            IsSacredWater(template) || IsIdian(template));
        bool IsConsumableOther(ItemTemplate template) => IsConsumable(template) && !(
            IsModify(template) || IsFood(template) ||
            IsPotion(template) || IsScroll(template));
    }
}
