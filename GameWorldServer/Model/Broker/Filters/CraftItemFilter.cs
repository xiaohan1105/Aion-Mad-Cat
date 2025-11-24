using GameWorldServer.Model.AionObject.Items.Templates;
using GameWorldServer.Model.Broker.Enums;
using GameWorldServer.Model.Craft.Enums;

namespace GameWorldServer.Model.Broker.Filters
{
    public class CraftItemFilter : ABrokerItemFilter
    {
        public override bool IsMatches(BrokerItemMask mask, ItemTemplate template)
        {
            var id = template.Id / 100000;
            switch (mask)
            {
                case BrokerItemMask.Other:
                case BrokerItemMask.Craft:
                    return (id == (int)BrokerItemMask.CraftMaterials && id == (int)BrokerItemMask.CraftDesign) || id == (int)BrokerItemMask.CraftEstima;
                case BrokerItemMask.CraftMaterialsCollection:
                    return (template.Id / 10000) == 15200;//TODO
                case BrokerItemMask.CraftMaterialsGain:
                    return (template.Id / 10000) == 15201;
                case BrokerItemMask.CraftMaterialsParts:
                    return (template.Id / 10000) == 15202;
                case BrokerItemMask.CraftDesignWeaponsmith:
                    return id == (int)BrokerItemMask.CraftDesign && template.CraftRecipeInfo.CombineSkill == CombineSkill.Weaponsmith;
                case BrokerItemMask.CraftDesignArmorsmith:
                    return id == (int)BrokerItemMask.CraftDesign && template.CraftRecipeInfo.CombineSkill == CombineSkill.Armorsmith;
                case BrokerItemMask.CraftDesignTailoring:
                    return id == (int)BrokerItemMask.CraftDesign && template.CraftRecipeInfo.CombineSkill == CombineSkill.Tailoring;
                case BrokerItemMask.CraftDesignHandiwork:
                    return id == (int)BrokerItemMask.CraftDesign && template.CraftRecipeInfo.CombineSkill == CombineSkill.Handiwork;
                case BrokerItemMask.CraftDesignAlchemy:
                    return id == (int)BrokerItemMask.CraftDesign && template.CraftRecipeInfo.CombineSkill == CombineSkill.Alchemy;
                case BrokerItemMask.CraftDesignCooking:
                    return id == (int)BrokerItemMask.CraftDesign && template.CraftRecipeInfo.CombineSkill == CombineSkill.Cooking;
                case BrokerItemMask.CraftDesignMenuisier:
                    return id == (int)BrokerItemMask.CraftDesign && template.CraftRecipeInfo.CombineSkill == CombineSkill.Menuisier;
                default:
                    return (int)mask == id;
            }
        }
    }
}
