using GameWorldServer.Model.AionObject.Items.Templates;
using GameWorldServer.Model.Broker.Enums;

namespace GameWorldServer.Model.Broker.Filters
{
    public class SkillItemFilter : ABrokerItemFilter
    {
        public override bool IsMatches(BrokerItemMask mask, ItemTemplate template)
        {
            var id = template.Id / 100000;
            switch (mask)
            {
                case BrokerItemMask.Other:
                case BrokerItemMask.SkillRelated:
                    return id == (int)BrokerItemMask.SkillRelatedStigma || id == (int)BrokerItemMask.SkillRelatedManual;
                case BrokerItemMask.SkillRelatedStigmaFighter:
                    return id == (int)BrokerItemMask.SkillRelatedStigma && template.Fighter != 0;
                case BrokerItemMask.SkillRelatedStigmaKnight:
                    return id == (int)BrokerItemMask.SkillRelatedStigma && template.Knight != 0;
                case BrokerItemMask.SkillRelatedStigmaAssassin:
                    return id == (int)BrokerItemMask.SkillRelatedStigma && template.Assassin != 0;
                case BrokerItemMask.SkillRelatedStigmaRanger:
                    return id == (int)BrokerItemMask.SkillRelatedStigma && template.Ranger != 0;
                case BrokerItemMask.SkillRelatedStigmaWizard:
                    return id == (int)BrokerItemMask.SkillRelatedStigma && template.Wizard != 0;
                case BrokerItemMask.SkillRelatedStigmaElementalist:
                    return id == (int)BrokerItemMask.SkillRelatedStigma && template.Elementalist != 0;
                case BrokerItemMask.SkillRelatedStigmaPriest:
                    return id == (int)BrokerItemMask.SkillRelatedStigma && template.Priest != 0;
                case BrokerItemMask.SkillRelatedStigmaChanter:
                    return id == (int)BrokerItemMask.SkillRelatedStigma && template.Chanter != 0;
                case BrokerItemMask.SkillRelatedStigmaBard:
                    return id == (int)BrokerItemMask.SkillRelatedStigma && template.Bard != 0;
                case BrokerItemMask.SkillRelatedStigmaGunner:
                    return id == (int)BrokerItemMask.SkillRelatedStigma && template.Gunner != 0;
                case BrokerItemMask.SkillRelatedStigmaRider:
                    return id == (int)BrokerItemMask.SkillRelatedStigma && template.Rider != 0;
                
                case BrokerItemMask.SkillRelatedManualFighter:
                    return id == (int)BrokerItemMask.SkillRelatedManual && template.Fighter != 0;
                case BrokerItemMask.SkillRelatedManualKnight:
                    return id == (int)BrokerItemMask.SkillRelatedManual && template.Knight != 0;
                case BrokerItemMask.SkillRelatedManualAssassin:
                    return id == (int)BrokerItemMask.SkillRelatedManual && template.Assassin != 0;
                case BrokerItemMask.SkillRelatedManualRanger:
                    return id == (int)BrokerItemMask.SkillRelatedManual && template.Ranger != 0;
                case BrokerItemMask.SkillRelatedManualWizard:
                    return id == (int)BrokerItemMask.SkillRelatedManual && template.Wizard != 0;
                case BrokerItemMask.SkillRelatedManualElementalist:
                    return id == (int)BrokerItemMask.SkillRelatedManual && template.Elementalist != 0;
                case BrokerItemMask.SkillRelatedManualPriest:
                    return id == (int)BrokerItemMask.SkillRelatedManual && template.Priest != 0;
                case BrokerItemMask.SkillRelatedManualChanter:
                    return id == (int)BrokerItemMask.SkillRelatedManual && template.Chanter != 0;
                case BrokerItemMask.SkillRelatedManualBard:
                    return id == (int)BrokerItemMask.SkillRelatedManual && template.Bard != 0;
                case BrokerItemMask.SkillRelatedManualGunner:
                    return id == (int)BrokerItemMask.SkillRelatedManual && template.Gunner != 0;
                case BrokerItemMask.SkillRelatedManualRider:
                    return id == (int)BrokerItemMask.SkillRelatedManual && template.Rider != 0;
                default:
                    return (int)mask == id;
            }
        }
    }
}
