using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using System.Threading.Tasks;

namespace LevelPathReader
{
    class Program
    {
        static void Main(string[] args)
        {
            //List<int> valueInt = new List<int>();
            //List<float> valueFloat = new List<float>();
            //byte[] bytes;
            //using (var reader = new BinaryReader(File.OpenRead(@"D:\Aion-LFP-Project\AL-Tools\Aion Extract\aion_extract\lc1\LC1-path.dat")))
            //{
            //    reader.BaseStream.Seek(128, SeekOrigin.Begin);
            //    short count = reader.ReadInt16();
            //    int tileCount = reader.ReadInt32();
            //    for (int j = 0; j < tileCount; j++)
            //    {
            //        short id = reader.ReadInt16();
            //        float x = reader.ReadSingle();
            //        float y = reader.ReadSingle();
            //    }
            //}
            Dictionary<int, NpcTemplate> clientTemplates = new Dictionary<int, NpcTemplate>();

            XmlSerializer ser = new XmlSerializer(typeof(NpcTemplates));
            NpcTemplates temps = (NpcTemplates)ser.Deserialize(File.OpenRead(@"C:\Users\Hikaru\Documents\Aion Mad Cat\GameWorldServer\Data\Templates\Npcs\client_npcs_npc.xml"));
            foreach (var item in temps.Templates)
            {
                clientTemplates.Add(item.Id, item);
            }
            temps = (NpcTemplates)ser.Deserialize(File.OpenRead(@"C:\Users\Hikaru\Documents\Aion Mad Cat\GameWorldServer\Data\Templates\Npcs\client_npcs_abyss_monster.xml"));
            foreach (var item in temps.Templates)
            {
                clientTemplates.Add(item.Id, item);
            }
            temps = (NpcTemplates)ser.Deserialize(File.OpenRead(@"C:\Users\Hikaru\Documents\Aion Mad Cat\GameWorldServer\Data\Templates\Npcs\client_npcs_monster.xml"));
            foreach (var item in temps.Templates)
            {
                clientTemplates.Add(item.Id, item);
            }
            temps = (NpcTemplates)ser.Deserialize(File.OpenRead(@"C:\Users\Hikaru\Documents\Aion Mad Cat\GameWorldServer\Data\Templates\Npcs\client_npcs_std_abyss_monster.xml"));
            foreach (var item in temps.Templates)
            {
                clientTemplates.Add(item.Id, item);
            }
            temps = (NpcTemplates)ser.Deserialize(File.OpenRead(@"C:\Users\Hikaru\Documents\Aion Mad Cat\GameWorldServer\Data\Templates\Npcs\client_npcs_std_monster.xml"));
            foreach (var item in temps.Templates)
            {
                clientTemplates.Add(item.Id, item);
            }
            ser = new XmlSerializer(typeof(NpcTemplates2));
            var temps2 = (NpcTemplates2)ser.Deserialize(File.OpenRead(@"C:\Users\Hikaru\Documents\Aion Mad Cat\GameWorldServer\Data\Templates\Npcs\npcs.xml"));

            foreach (var item in temps2.Templates)
            {
                if (clientTemplates.ContainsKey(item.Id))
                {
                    item.m_npcFunctionType = clientTemplates[item.Id].m_npcFunctionType;
                    if(item.m_npcFunctionType != null)
                    {
                        Console.WriteLine($"Added npc function type {item.Id} type: {item.m_npcFunctionType}");
                    }
                }
            }
            ser.Serialize(File.Create(@"C:\Users\Hikaru\Documents\Aion Mad Cat\GameWorldServer\Data\Templates\Npcs\npcs2.xml"), temps2);
            Console.ReadLine();
        }
    }
    [XmlRoot("npc_clients")]
    public class NpcTemplates
    {
        [XmlElement("npc_client")]
        public List<NpcTemplate> Templates;
    }
    [XmlRoot("npcs")]
    public class NpcTemplates2
    {
        [XmlElement("npc")]
        public List<NpcTemplate> Templates;
    }
    public class NpcTemplate
    {
        [XmlElement("id")]
        public int Id;
        [XmlElement("name")]
        public string m_name;
        [XmlElement("desc")]
        public string Description;
        [XmlElement("npc_title")]
        public string NpcTitle;

        [XmlElement("npc_function_type")]
        public string m_npcFunctionType;

        [XmlAnyElement]
        public List<XmlElement> OtherElements;
    }
}
