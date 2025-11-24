using System.Xml.Serialization;
using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;

namespace SourceObjectsBuilder
{
    class Program
    {
        static void Main(string[] args)
        {
            ///Door and Bridge
            ///Builds
            ///Gather
            ///Housing objects
            ///Items -> etc...tool_type and combineskill
            ///

            HashSet<string> sourceTypes = new HashSet<string>();
            var ser = new XmlSerializer(typeof(HousingBuildings));

            using (var reader = File.OpenRead(@"E:\Aion\Debug\Client\Data\Housing\client_housing_building.xml"))
            {
                
                var objects = (HousingBuildings)ser.Deserialize(reader);
                foreach (var item in objects.Builds)
                {
                    foreach (var field in item.GetType().GetFields())
                    {
                        field.SetValue(item, Normalize((string)field.GetValue(item)));
                    }
                }

                var names = objects.Builds.Select(s => s.Category);
                foreach (var item in names)
                {
                    sourceTypes.Add(item);
                }
                using (var writer = File.OpenWrite(@".\housing_building.xml"))
                {
                    new XmlSerializer(typeof(HousingBuildings_S)).Serialize(writer, new HousingBuildings_S
                    {
                        Builds = new List<HousingBuilding>(objects.Builds)
                    });
                }
            }
            
            ser = new XmlSerializer(typeof(GatherSrcs));

            using (var reader = File.OpenRead(@"E:\Aion\Debug\Client\Data\Gather\gather_src.xml"))
            {
                var objects = (GatherSrcs)ser.Deserialize(reader);
                foreach (var item in objects.Sources)
                {
                    foreach (var field in item.GetType().GetFields())
                    {
                        field.SetValue(item, Normalize((string)field.GetValue(item)));
                    }
                }

                var names = objects.Sources.Select(s => s.Category);
                foreach (var item in names)
                {
                    sourceTypes.Add(item);
                }
                using (var writer = File.OpenWrite(@".\gather_src.xml"))
                {
                    ser.Serialize(writer, objects);
                }
            }
            ser = new XmlSerializer(typeof(HousingObjects));

            using (var reader = File.OpenRead(@"E:\Aion\Debug\Client\Data\Housing\client_housing_object.xml"))
            {
                var objects = (HousingObjects)ser.Deserialize(reader);
                foreach (var item in objects.Objects)
                {
                    foreach (var field in item.GetType().GetFields())
                    {
                        field.SetValue(item, Normalize((string)field.GetValue(item)));
                    }
                }

                var names = objects.Objects.Select(s => s.Category);
                foreach (var item in names)
                {
                    sourceTypes.Add(item);
                }
                using (var writer = File.OpenWrite(@".\housing_object.xml"))
                {
                    new XmlSerializer(typeof(HousingObjects_S)).Serialize(writer, new HousingObjects_S
                    {
                        Objects = new List<HousingObject>(objects.Objects)
                    });
                }
            }
            SourceItems_S items = new SourceItems_S
            {
                Items = new List<SourceItem>()
            };
            ser = new XmlSerializer(typeof(SourceItems));

            using (var reader = File.OpenRead(@"E:\Aion\Debug\Client\Data\Items\client_items_armor_1.xml"))
            {
                var objects = (SourceItems)ser.Deserialize(reader);
                items.Items.AddRange(objects.Items.Where(i => i.ToolType != null && i.Combineskill != null));
            }
            using (var reader = File.OpenRead(@"E:\Aion\Debug\Client\Data\Items\client_items_armor_2.xml"))
            {
                var objects = (SourceItems)ser.Deserialize(reader);
                items.Items.AddRange(objects.Items.Where(i => i.ToolType != null && i.Combineskill != null));
            }
            using (var reader = File.OpenRead(@"E:\Aion\Debug\Client\Data\Items\client_items_etc.xml"))
            {
                var objects = (SourceItems)ser.Deserialize(reader);
                items.Items.AddRange(objects.Items.Where(i => i.ToolType != null && i.Combineskill != null));
            }
            using (var reader = File.OpenRead(@"E:\Aion\Debug\Client\Data\Items\client_items_misc.xml"))
            {
                var objects = (SourceItems)ser.Deserialize(reader);
                items.Items.AddRange(objects.Items.Where(i => i.ToolType != null && i.Combineskill != null));
            }

            foreach (var item in items.Items)
            {
                foreach (var field in item.GetType().GetFields())
                {
                    field.SetValue(item, Normalize((string)field.GetValue(item)));
                }
            }

            foreach (var item in sourceTypes)
            {
                Console.WriteLine(item);
            }


            using (var writer = File.OpenWrite(@".\items_src.xml"))
            {
                new XmlSerializer(typeof(SourceItems_S)).Serialize(writer, items);
            }
            Console.ReadLine();
        }
        public static string Normalize(string str)
        {
            if (str == null)
                return null;
            return str.ToLower().Trim().Replace("\0", "");
        }
    }
    [XmlRoot("items_src")]
    public class SourceItems_S
    {
        [XmlElement("item_src")]
        public List<SourceItem> Items;
    }
    [XmlRoot("housing_objects")]
    public class HousingObjects_S
    {
        [XmlElement("housing_object")]
        public List<HousingObject> Objects;
    }
    [XmlRoot("housing_buildings")]
    public class HousingBuildings_S
    {
        [XmlElement("housing_building")]
        public List<HousingBuilding> Builds;
    }
}
