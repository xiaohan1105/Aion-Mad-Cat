using Common.Utilities;
using Common.Utilities.Collections;
using GameWorldServer.Data;
using GameWorldServer.Database.Model;
using GameWorldServer.Model.AionObject.Enums;
using GameWorldServer.Model.AionObject.Items.Enums;
using GameWorldServer.Model.AionObject.Items.Templates;
using GameWorldServer.Model.AionObject.Items.Templates.Enchantment;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Skills.Services;
using GameWorldServer.Model.Stats.Functions.Enchantment;
using GameWorldServer.Model.World.Services;
using GameWorldServer.Network.Aion.Server;
using System;
using System.Linq;

namespace GameWorldServer.Model.AionObject.Items.Services
{
    public sealed class ItemEnchantmentService
    {
        private static FuncEqualityComparer<AEnchantmentFunction> InlineEqualityComparer = new FuncEqualityComparer<AEnchantmentFunction>((a, b) => a.EnchantmentStatType == b.EnchantmentStatType && a.Value > b.Value && a.IsBonuse == b.IsBonuse && a.IsPercent == b.IsPercent);
        public static IEnchantmentTable GetItemEnchantmentTable(ItemTemplate template)
        {
            var name = GetItemEnchantmentName(template);

            if (template.Authorizenable)
            {
                if (DataManager.Instance.ItemAuthorizeTable.Contains(name))
                {
                    return DataManager.Instance.ItemAuthorizeTable[name];
                }
            }
            if (template.Enchantable)
            {
                if (DataManager.Instance.ItemEnchantTable.Contains(name))
                {
                    return DataManager.Instance.ItemEnchantTable[name];
                }
            }
            return null;
        }
        public static EnchantmentBonus CalcEnchantmentBonus(ItemObject item)
        {
            UniqueList<AEnchantmentFunction> functions = new UniqueList<AEnchantmentFunction>(InlineEqualityComparer);

            DBItemEnchantmentRandomRange randomRange;

            IEnchantmentTable table = item.Template.EnchantmentTable;
            byte level = 0;
            byte maxLevel = 15;

            if (item.Template.Enchantable) { level = item.EnchantLevel; maxLevel = item.Template.MaxEnchantValue.Value; }
            if (item.Template.Authorizenable) { level = item.AuthorizeLevel; maxLevel = item.Template.MaxAuthorize.Value; }

            if (table != null)
            {
                if (table.EnchantAttrs != null)
                {
                    foreach (var attrs in table.EnchantAttrs)
                    {
                        if (attrs.Level <= maxLevel && attrs.Level <= level)
                        {
                            foreach (var function in attrs.StatFunctions)
                            {
                                functions.Add(function);
                            }
                        }
                        else break;
                    }
                }
                if (table.StartLimitless <= level)
                {
                    if (table.LimitlessAttrs != null)
                    {
                        int value, existValue;
                        foreach (var attr in table.LimitlessAttrs)
                        {
                            randomRange = null;
                            value = ((level - maxLevel) < 0 ? level : (level - maxLevel)) * attr.Value;
                            existValue = functions.FirstOrDefault(f => f.EnchantmentStatType == attr.StatName)?.Value ?? 0;

                            if (attr.RandomEnchant.HasValue && attr.RandomEnchant.Value <= level)
                            {
                                if (!item.DBItemEnchantmentRandomRanges.ContainsKey(attr.StatName))
                                {
                                    item.DBItemEnchantmentRandomRanges.Add(attr.StatName, new DBItemEnchantmentRandomRange(item.ObjectId, attr.StatName));
                                }
                                randomRange = item.DBItemEnchantmentRandomRanges[attr.StatName];
                                if (randomRange.GetValue(level) == 0)
                                {
                                    randomRange.SetValue(level, Utility.Random.Next(1, attr.RandomRange.Value + 1));
                                }
                            }
                            if (attr.Percent)
                            {
                                functions.Add(new EnchantmentPercentFunction(attr.StatName, existValue + value + (randomRange?.Value ?? 0), attr.Bonus));
                            }
                            else
                            {
                                functions.Add(new EnchantmentAddFunction(attr.StatName, existValue + value + (randomRange?.Value ?? 0), attr.Bonus));
                            }
                        }
                    }
                }
            }

            return new EnchantmentBonus(functions);
        }
        public static int[] CalcEnchantmentSkills(ItemObject item, out int[] removedSkills)
        {
            int[] skills = new int[3];
            removedSkills = item.ExceedSkills;

            if (item.Template.ExceedSkillSet != null)
            {
                var skillC = (item.EnchantLevel - 10) / 10;
                if (skillC >= 1)
                {
                    skills[0] = item.Template.ExceedSkillSet.EnchantSkill01Template?.Id ?? 0;
                    removedSkills[0] = 0;
                }
                if (skillC >= 2)
                {
                    skills[1] = item.Template.ExceedSkillSet.EnchantSkill02Template?.Id ?? 0;
                    removedSkills[1] = 0;
                }
                if (skillC >= 3)
                {
                    skills[2] = item.Template.ExceedSkillSet.EnchantSkill03Template?.Id ?? 0;
                    removedSkills[2] = 0;
                }
            }

            return skills;
        }
        public static void CalcEnchantmentSkillBonus(ItemObject item, out int enchantSkillBoost, out byte enchantSkillBoostLvl)
        {
            enchantSkillBoost = 0;
            enchantSkillBoostLvl = 0;

            if (item.Template.EnchantSkillBoost == null) return;

            var rnd = Utility.Random.Next(1000);

            foreach (var skill in item.Template.EnchantSkillBoost.EnchantSkills)
            {
                if (rnd <= skill.Prob)
                {
                    var skills = DataManager.Instance.SkillTemplates.GetGroupSkills(skill.GroupName);
                    if (skills != null)
                    {
                        enchantSkillBoost = skills.First().Id;
                        break;
                    }
                }
            }
            rnd = Utility.Random.Next(1000);
            for (int i = item.Template.EnchantSkillBoost.EnchantLvlProbs.Length - 1; i >= 0; i--)
            {
                if (rnd <= item.Template.EnchantSkillBoost.EnchantLvlProbs[i].Prob)
                {
                    enchantSkillBoostLvl = (byte)(i + 1);
                    return;
                }
            }
        }
        public static bool EnchantmentItemSuccess(PlayerObject player, ItemObject usingItem, ItemObject targetItem, int materialItemId, out byte newLevel)//TODO Estima rate
        {
            byte addLvl = 1;

            //TODO Crit bonus levels calculation

            var propLvl = newLevel = (byte)((targetItem.Template.Authorizenable ? targetItem.AuthorizeLevel : targetItem.EnchantLevel) + addLvl);

            float success;

            if (propLvl >= 35)
            {
                success = 90f / (propLvl / 35f) / (1.1f + ((propLvl - 35) * 0.2f));
            }
            else if (propLvl >= 30)
            {
                success = 220f / (propLvl / 30f);
            }
            else if (propLvl >= 25)
            {
                success = 320f / (propLvl / 25f);
            }
            else if (propLvl >= 20)
            {
                success = 420f / (propLvl / 20f);
            }
            else if (propLvl >= 15)
            {
                success = 520f / (propLvl / 15f);
            }
            else
            {
                success = 700f / (propLvl / 15f);
            }

            if (materialItemId != 0)
            {
                var template = DataManager.Instance.ItemTemplates[materialItemId];

                success += template.SubEnchantMaterialEffect;
            }

            if (success >= 950)
            {
                success = 950;
            }

            var rnd = Utility.Random.Next(1000);

            bool result = player.AdminSettings.Enchant100 ? true : success >= rnd;

            if (!result)
            {
                var maxLvl = targetItem.Template.Authorizenable ? targetItem.Template.MaxAuthorize.Value : targetItem.Template.MaxEnchantValue.Value;
                if (propLvl < 15)
                {
                    if (maxLvl == 0)
                    {
                        newLevel--;
                    }
                    else if (propLvl > maxLvl + targetItem.MaxEnchantBonus)
                    {
                        newLevel = (byte)(maxLvl + targetItem.MaxEnchantBonus);
                    }
                    else
                    {
                        newLevel--;
                    }
                }
                else if (propLvl >= 35)
                {
                    newLevel = 35;
                }
                else if (propLvl >= 30)
                {
                    newLevel = 30;
                }
                else if (propLvl >= 25)
                {
                    newLevel = 25;
                }
                else if (propLvl >= 20)
                {
                    newLevel = 20;
                }
                else if (propLvl >= 15)
                {
                    newLevel = 15;
                }
            }

            if (player.IsAdmin)
            {
                player.SendMessage($"Enchantment Success: {success} Rnd: {rnd} New lvl: {newLevel} Enchant100: {player.AdminSettings.Enchant100}");
            }

            return result;
        }
        public static bool ManastoneSuccess(PlayerObject player, ItemObject usingItem, ItemObject targetItem, int materialItemId, bool manastoneSlot)
        {
            byte itemLvl = manastoneSlot ? targetItem.Template.Level : targetItem.CompoundTemplate.Level;

            byte stoneLevel = usingItem.Template.Level;
            byte slotLevel = (byte)(10 * MathF.Ceiling((itemLvl + 10) / 10));

            float success = 500f;

            byte stoneCount = manastoneSlot ? targetItem.ManastoneCount : targetItem.CompoundManastoneCount;

            success += usingItem.Template.Quality == QualityType.Common ? 250f : 150f;

            success += (slotLevel - stoneLevel) / (stoneCount * 1250f + 1.75f);

            if (materialItemId != 0)
            {
                var template = DataManager.Instance.ItemTemplates[materialItemId];

                success += template.SubEnchantMaterialEffect;
            }

            var rnd = Utility.Random.Next(1000);

            bool result = player.AdminSettings.Enchant100 ? true : success >= rnd;

            if (player.IsAdmin)
            {
                player.SendMessage($"Manastone Success: {success} Rnd: {rnd} Enchant100: {player.AdminSettings.Enchant100}");
            }

            return result;
        }
        public static void EnchantmentItem(PlayerObject player, ItemObject item, int enchantCount)
        {
            int oldEffectMask = item.EffectMask;

            if (item.Template.Authorizenable)
                item.AuthorizeLevel = (byte)(item.AuthorizeLevel + enchantCount);
            else
                item.EnchantLevel = (byte)(item.EnchantLevel + enchantCount);

            item.Enchantmenting = true;

            if (item.Equiped)
                item.UnapplyEnchantBonuses(player);

            item.CalculateEnchanment();

            ItemService.UpdateItem(player, item, ItemUpdateType.StatsChange);

            item.Enchantmenting = false;

            if (item.Equiped)
            {
                item.ApplyEnchantBonuses(player);

                if (item.Template.IsStigma)
                {
                    SkillService.UpdateStigmaSkills(player, item);
                }

                player.PlayerStats.UpdateStatInfo();
                if (oldEffectMask != item.EffectMask)
                {
                    player.PlayerController.OnUpdateAppearance();
                }
            }
        }
        public static void CompoundItem(PlayerObject player, uint itemObjectId, uint compoundItemObjId)
        {
            var item = player.Inventory.GetItem(itemObjectId);
            var compoundItem = player.Inventory.GetItem(compoundItemObjId);

            if (item == null || compoundItem == null)
            {
                return;
            }

            long price = PricesService.Instance.GetCompoundPrice(player.Race, item);

            if (!ItemService.RemoveKinah(player, price))
            {
                player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_COMPOUND_ERROR_NOT_ENOUGH_MONEY(item.Template.Description.AionId, compoundItem.Template.Description.AionId));
                return;
            }
            if (item.HasCompound)
            {
                player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_COMPOUND_ERROR_NOT_AVAILABLE(item.Template.Description.AionId));
                return;
            }
            if (compoundItem.HasCompound)
            {
                player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_COMPOUND_ERROR_NOT_AVAILABLE(compoundItem.Template.Description.AionId));
                return;
            }

            if (!item.Template.IsTwoHandWeapon)
            {
                player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_COMPOUND_ERROR_NOT_AVAILABLE(item.Template.Description.AionId));
                return;
            }

            if (item.Template.WeaponType != compoundItem.Template.WeaponType)
            {
                player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_COMPOUND_ERROR_DIFFERENT_TYPE);
                return;
            }

            if (compoundItem.Template.Level > item.Template.Level)
            {
                player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_COMPOUND_ERROR_MAIN_REQUIRE_HIGHER_LEVEL);
                return;
            }

            item.SetCompoundItem(compoundItem);

            ItemService.DeleteItem(player, compoundItemObjId, ItemRemoveType.Use);

            ItemService.UpdateItem(player, item, ItemUpdateType.StatsChange);

            player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_COMPOUND_SUCCESS(item.Template.Description.AionId, compoundItem.Template.Description.AionId));
        }
        private static string GetItemEnchantmentName(ItemTemplate template)
        {
            if (template.EnchantName != null) return template.EnchantName;
            if (template.AuthorizeName != null) return template.AuthorizeName;
            switch (template.WeaponType)
            {
                case WeaponType.Dagger:
                    return "dagger";
                case WeaponType.Mace:
                    return "mace";
                case WeaponType.Sword:
                    return "sword";
                case WeaponType.Toolhoe:
                    return "dagger";
                case WeaponType.Book:
                    return "book";
                case WeaponType.Orb:
                    return "orb";
                case WeaponType.Polearm:
                    return "polearm";
                case WeaponType.Staff:
                    return "staff";
                case WeaponType.Sword2H:
                    return "2hsword";
                case WeaponType.Toolpick:
                    return "toolpick";
                case WeaponType.Toolrod:
                    return "toolrod";
                case WeaponType.Bow:
                    return "bow";
                case WeaponType.Revorver:
                    return "gun";
                case WeaponType.Cannon:
                    return "cannon";
                case WeaponType.Harp:
                    return "harp";
                case WeaponType.KeyBlade:
                    return "keyblade";
                case WeaponType.DhSword:
                    return "dhsword";
                case WeaponType.DhGauntlet:
                    return "dhgauntlet";
                case WeaponType.Wand:
                    return "wand";
                case WeaponType.DhMagichand:
                    return "dhmagichand";
                case WeaponType.NoWeapon:
                    if (template.IsShield)
                    {
                        return "shield";
                    }
                    if (template.IsWing)
                    {
                        return "wing";
                    }
                    switch (template.ArmorType)
                    {
                        case ArmorType.Robe:
                            switch (template.EquipmentSlots)
                            {
                                case EquipmentSlot.Torso:
                                    return "rb_torso";
                                case EquipmentSlot.Hands:
                                    return "rb_gloves";
                                case EquipmentSlot.Foot:
                                    return "rb_shoes";
                                case EquipmentSlot.Shoulders:
                                    return "rb_shoulder";
                                case EquipmentSlot.Legs:
                                    return "rb_pants";
                                default:
                                    break;
                            }
                            break;
                        case ArmorType.Leather:
                            switch (template.EquipmentSlots)
                            {
                                case EquipmentSlot.Torso:
                                    return "lt_torso";
                                case EquipmentSlot.Hands:
                                    return "lt_gloves";
                                case EquipmentSlot.Foot:
                                    return "lt_shoes";
                                case EquipmentSlot.Shoulders:
                                    return "lt_shoulder";
                                case EquipmentSlot.Legs:
                                    return "lt_pants";
                                default:
                                    break;
                            }
                            break;
                        case ArmorType.Plate:
                            switch (template.EquipmentSlots)
                            {
                                case EquipmentSlot.Torso:
                                    return "pl_torso";
                                case EquipmentSlot.Hands:
                                    return "pl_gloves";
                                case EquipmentSlot.Foot:
                                    return "pl_shoes";
                                case EquipmentSlot.Shoulders:
                                    return "pl_shoulder";
                                case EquipmentSlot.Legs:
                                    return "pl_pants";
                                default:
                                    break;
                            }
                            break;
                        case ArmorType.Chain:
                            switch (template.EquipmentSlots)
                            {
                                case EquipmentSlot.Torso:
                                    return "ch_torso";
                                case EquipmentSlot.Hands:
                                    return "ch_gloves";
                                case EquipmentSlot.Foot:
                                    return "ch_shoes";
                                case EquipmentSlot.Shoulders:
                                    return "ch_shoulder";
                                case EquipmentSlot.Legs:
                                    return "ch_pants";
                                default:
                                    break;
                            }
                            break;
                        default:
                            switch (template.EquipmentSlots)
                            {
                                case EquipmentSlot.Head:
                                    return "head";
                                case EquipmentSlot.EitherEar:
                                    return "earring";
                                case EquipmentSlot.EitherFinger:
                                    return "ring";
                                case EquipmentSlot.Neck:
                                    return "necklace";
                                case EquipmentSlot.Waist:
                                    return "belt";
                                case EquipmentSlot.Plume:
                                    return "tshirt_physical";//TODO magical and physical
                                case EquipmentSlot.Bracelet:
                                    break;
                                default:
                                    break;
                            }
                            break;
                    }
                    break;
                default:
                    break;
            }
            return "";
        }
    }
}
