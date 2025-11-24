using Common.Startup;
using Common.Startup.Attributes;
using Common.Startup.Enums;
using Common.Utilities.Patterns;
using GameWorldServer.Data;
using GameWorldServer.Model.AionObject.Enums;
using GameWorldServer.Model.AionObject.Items;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using GameWorldServer.Model.Mail.Enums;
using System;

namespace GameWorldServer.Model.World.Services
{
    [Startup(StartupType.World)]
    public class PricesService : Singleton<PricesService>, IStartup
    {
        #region Variables
        protected const float m_globalPricesMultiplier = 1f;

        protected float m_taxLight;
        protected float m_taxDark;
        protected float m_priceLight;
        protected float m_priceDark;
        #endregion
        #region Properties
        public float GlobalPricesMultiplier => m_globalPricesMultiplier;
        public byte GlobalPricesRate => (byte)(m_globalPricesMultiplier * 100f);
        #endregion
        public void Initialize()
        {
            float influence;
            float prices, tax;
            for (int i = 0; i < 2; i++)
            {
                influence = i == 0 ? InfluenceService.Instance.GlobalLightInfluence : InfluenceService.Instance.GlobalDarkInfluence;
                if (influence > .5f) 
                    prices = MathF.Round(100f - ((influence - .5f) / 2) * 100f);
                else
                    prices = MathF.Round(100f + ((.5f - influence) / 2) * 100f);

                if (influence < .5f)
                    tax = MathF.Round(100f + ((.5f - influence) / 4) * 100f);
                else
                    tax = 100f;

                if (i == 0)
                {
                    m_priceLight = prices;
                    m_taxLight = tax;
                }
                else 
                { 
                    m_priceDark = prices;
                    m_taxDark = tax;
                }
            }
        }
        public byte GetTaxRate(Race race) => (byte)(race == Race.PcLight ? m_taxLight : m_taxDark);
        public byte GetPriceRate(Race race) => (byte)(race == Race.PcLight ? m_priceLight : m_priceDark);
        public float GetTaxMultiplier(Race race) => (race == Race.PcLight ? m_taxLight : m_taxDark) / 100f;
        public float GetPriceMultiplier(Race race) => (race == Race.PcLight ? m_priceLight : m_priceDark) / 100f;
        public long GetPrice(Race race, double constans)
        {
            var round = MathF.Round(m_globalPricesMultiplier + GetTaxMultiplier(race) + GetPriceMultiplier(race), 1, MidpointRounding.AwayFromZero);
            return (long)Math.Round(constans * (round - 2f));
        }

        public long GetMailPrice(MailType type, long kinah, ItemObject itemObject, long itemCount)
        {//TODO price
            return 10;
        }

        public long GetInventoryGrowthPriece(byte cubeLvl)
        {
            switch (cubeLvl)
            {
                case 0: return 1000;
                case 1: return 10000;
                case 2: return 50000;
                case 3: return 150000;
                case 4: return 300000;
                case 5: return 3000000;
                case 6: return 6000000;
                case 7: return 12000000;
                case 8: return 24000000;
                case 9: return 48000000;
                default:
                    return 0;
            }
        }

        public long GetManastonePrice(Race race, ItemObject item)
        {
            switch (item.Template.Quality)
            {
                case QualityType.Epic:
                    return GetPrice(race, 4050);
                case QualityType.Mythic:
                    return GetPrice(race, 12150);
            }
            return GetPrice(race, 1);
        }
        public long GetCompoundPrice(Race race, ItemObject item)
        {
            switch (item.Template.Quality)//TODO Check
            {
                case QualityType.Rare:
                    return GetPrice(race, 200 * item.Template.Level * item.Template.Level);
                case QualityType.Legendary:
                    return GetPrice(race, 300 * item.Template.Level * item.Template.Level);
                case QualityType.Unique:
                    return GetPrice(race, 400 * item.Template.Level * item.Template.Level);
                case QualityType.Epic:
                    return GetPrice(race, 500 * item.Template.Level * item.Template.Level);
                case QualityType.Mythic:
                    return GetPrice(race, 600 * item.Template.Level * item.Template.Level);
                case QualityType.Ancient:
                    return GetPrice(race, 700 * item.Template.Level * item.Template.Level);
            }
            return GetPrice(race, 100);
        }
        public long GetSupplementPrice(Race race, int materialItemId)
        {
            var template = DataManager.Instance.ItemTemplates[materialItemId];

            var cons = 1d;

            if (template.Desc.Contains("_05"))
                cons = 14400;
            else if (template.Desc.Contains("_10"))
                cons = 57600;
            else if (template.Desc.Contains("_15"))
                cons = 230400;

            switch (template.Quality)
            {
                case QualityType.Mythic:
                    cons *= 4;
                    break;
                case QualityType.Epic:
                    cons *= 2;
                    break;
                default:
                    break;
            }
            return GetPrice(race, cons);
        }
        public long GetIdianGodstonePrice(Race race, ItemObject item)
        {
            switch (item.Template.Quality)
            {
                case QualityType.Common:
                    return GetPrice(race, 200);
                case QualityType.Rare:
                    return GetPrice(race, 600);
                case QualityType.Legendary:
                    return GetPrice(race, 1800);
                case QualityType.Unique:
                    return GetPrice(race, 5400);
                case QualityType.Epic:
                    return GetPrice(race, 16200);
            }
            return GetPrice(race, 100);
        }
        public long GetEnchantmentPrice(Race race, ItemObject item)
        {
            var maxEnchantment = item.Template.MaxEnchantValue;
            var enchantmentLevel = item.EnchantLevel;
            if (enchantmentLevel < maxEnchantment || maxEnchantment == null)
            {
                switch (item.Template.Quality)
                {
                    case QualityType.Legendary:
                        return GetPrice(race, 900);
                    case QualityType.Unique:
                        return GetPrice(race, 2700);
                    case QualityType.Epic:
                        return GetPrice(race, 8100);
                    case QualityType.Mythic:
                        return GetPrice(race, 24300);
                }
            }
            else
            {
                var sub = enchantmentLevel > 15 ? enchantmentLevel - 15 : 0;
                switch (item.Template.Quality)
                {
                    case QualityType.Unique://Fine
                        switch (sub)
                        {
                            case 0:
                                return GetPrice(race, 1000000);
                            case 1:
                                return GetPrice(race, 1400000);
                            case 2:
                                return GetPrice(race, 1900000);
                            case 3:
                                return GetPrice(race, 2600000);
                            case 4:
                                return GetPrice(race, 3500000);
                            case 5:
                                return GetPrice(race, 4700000);
                            case 6:
                                return GetPrice(race, 6300000);
                            case 7:
                                return GetPrice(race, 8500000);
                            case 8:
                                return GetPrice(race, 11000000);
                            case 9:
                                return GetPrice(race, 15000000);
                            case 10:
                                return GetPrice(race, 20000000);
                            default:
                                return GetPrice(race, 27000000);
                        }
                    case QualityType.Mythic://Fine
                        switch (sub)
                        {
                            case 0:
                                return GetPrice(race, 4500000);
                            case 1:
                                return GetPrice(race, 6000000);
                            case 2:
                                return GetPrice(race, 8000000);
                            case 3:
                                return GetPrice(race, 11000000);
                            case 4:
                                return GetPrice(race, 15000000);
                            case 5:
                                return GetPrice(race, 20000000);
                            case 6:
                                return GetPrice(race, 27000000);
                            case 7:
                                return GetPrice(race, 36000000);
                            case 8:
                                return GetPrice(race, 49000000);
                            case 9:
                                return GetPrice(race, 66000000);
                            case 10:
                                return GetPrice(race, 89000000);
                            default:
                                return GetPrice(race, 120000000);
                        }
                    case QualityType.Epic://Fine
                        switch (sub)
                        {
                            case 0:
                                return GetPrice(race, 2000000);
                            case 1:
                                return GetPrice(race, 3000000);
                            case 2:
                                return GetPrice(race, 4000000);
                            case 3:
                                return GetPrice(race, 5000000);
                            case 4:
                                return GetPrice(race, 7000000);
                            case 5:
                                return GetPrice(race, 9000000);
                            case 6:
                                return GetPrice(race, 12000000);
                            case 7:
                                return GetPrice(race, 16000000);
                            case 8:
                                return GetPrice(race, 22000000);
                            case 9:
                                return GetPrice(race, 30000000);
                            case 10:
                                return GetPrice(race, 41000000);
                            default:
                                return GetPrice(race, 55000000);
                        }
                }
            }
            return GetPrice(race, 25000);
        }
    }
}
