using ServerFilesGenerator.Models.Client.Items;
using ServerFilesGenerator.Models.Server.Items;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace ServerFilesGenerator.Generators
{
    public class ItemsTemplatsGenerator : ITemplateGenerator
    {
        IEnumerable<ClientItems> _clientItems;
        public void GeneralTemplateFiles(string outPath)
        {
            ReadFiles();
            WriteFiles(outPath);
        }
        void ReadFiles()
        {
            _clientItems = DataManager.GetTemplates<ClientItems>("client_items_");
        }
        void WriteFiles(string outPath)
        {
            TextWriter writer;
            XmlSerializer ser;
            ServerItems serverItems;
            foreach (var items in _clientItems)
            {
                writer = new StreamWriter(Path.Combine(outPath, Path.GetFileName(items.Name)));
                ser = new XmlSerializer(typeof(ServerItems));

                serverItems = new ServerItems();
                serverItems.ItemTemplates = new List<ServerItemTemplate>();
                ServerItemTemplate itemTemplate;
                foreach (var item in items.Templates)
                {
                    itemTemplate = new ServerItemTemplate()
                    {
                        ItemId = (uint)item.ID,
                        Name = item.Name,
                        Description = item.Description,
                        Level = item.Level,
                        Mask = item.Mask,
                        HighDeva = item.ItemHighdeva,
                        MaxStackCount = item.MaxStackCount,
                        Propertie = new Propertie()
                        {
                            ArmorType = item.ArmorType,
                            AttackType = item.AttackType,
                            ItemType = item.ItemType,
                            WeaponType = item.WeaponType,
                            EquipmentSlot = item.EquipmentSlot,
                            Quality = item.Quality,
                            Price = new ItemPrice()
                            {
                                Price = item.Price,
                                LunaPrice = item.LunaPrice,
                                PriceAbyss = item.PriceAbyss
                            },
                            LevelRestrict = new LevelRestricts(),
                        },
                        ItemStats = new ItemStats()
                        {
                            BasicStat = new BasicStat()
                            {
                                Agility = item.Agility,
                                AttackDelay = item.AttackDelay,
                                AttackRange = item.AttackRange,
                                Block = item.Block,
                                DamageMax = item.DamageMax,
                                DamageMin = item.DamageMin,
                                DamageReduce = item.DamageReduce,
                                Dodge = item.Dodge,
                                HitCount = item.HitCount,
                                Knowledge = item.Knowledge,
                                MagicalAccuracy = item.MagicalAccuracy,
                                MagicalDefend = item.MagicalDefend,
                                MagicalResist = item.MagicalResist,
                                MagicalSkillBoost = item.MagicalSkillBoost,
                                MagicalSkillBoostResist = item.MagicalSkillBoostResist,
                                MaxHp = item.MaxHp,
                                Parry = item.Parry,
                                PhysicalAccuracy = item.PhysicalAccuracy,
                                PhysicalCritical = item.PhysicalCritical,
                                PhysicalCriticalReduceRate = item.PhysicalCriticalReduceRate,
                                PhysicalDefend = item.PhysicalDefend,
                                ReduceMax = item.ReduceMax,
                                Strength = item.Strength,
                            },
                            BonusAttr = new BonusAttr()
                            {
                                Bonus = new List<Bonus>()
                            }
                        }
                    };
                    if(item.Modifiers.Count > 0)
                    {
                        foreach (var mod in item.Modifiers)
                        {
                            itemTemplate.ItemStats.BonusAttr.Bonus.Add(new Bonus()
                            {
                                Name = mod.Key,
                                Value = (int)mod.Value.Value,
                                Percent = mod.Value.Percent,
                            });
                        }
                    }
                    if(item.CharLevelMin.Count > 0)
                    {
                        itemTemplate.Propertie.LevelRestrict.LevelRestrict = new List<LevelRestrict>();
                        foreach (var min in item.CharLevelMin)
                        {
                            itemTemplate.Propertie.LevelRestrict.LevelRestrict.Add(new LevelRestrict()
                            {
                                PlayerClass = min.Key,
                                MinLvl = min.Value
                            });
                        }
                        foreach (var level in itemTemplate.Propertie.LevelRestrict.LevelRestrict)
                        {
                            if (item.CharLevelMax.ContainsKey(level.PlayerClass))
                            {
                                level.MaxLvl = item.CharLevelMax[level.PlayerClass];
                            }
                        }
                    }
                    serverItems.ItemTemplates.Add(itemTemplate);
                }
                ser.Serialize(writer, serverItems);
                writer.Close();
            }
        }
    }
}
