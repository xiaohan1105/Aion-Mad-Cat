using System;
using System.Collections.Generic;
using System.Xml;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using WorldInfoGenerator.FileFormats.Pak;
using System.Xml.Serialization;
using WorldInfoGenerator.Models;
using System.Linq;

namespace WorldInfoGenerator
{
    class Program
    {
        static string _worldPath = @"D:\Aion-LFP-Project\liveforplay-aion\LiveforPlay\LiveforPlay\bin\Debug\Client\Data\World";
        static string _npcsPath = @"D:\Aion-LFP-Project\liveforplay-aion\LiveforPlay\LiveforPlay\bin\Debug\Client\Data\Npcs";
        //D:\Aion-LFP-Project\liveforplay-aion\LiveforPlay\LiveforPlay\bin\Debug\Client\Data\World
        //D:\Aion-LFP-Project\liveforplay-aion\LiveforPlay\LiveforPlay\bin\Debug\Client\Levels
        static Dictionary<string, ClientZones> zones;
        static Dictionary<string, WorldMapData> worldsByName;
        static Dictionary<int, NpcTemplate> npcById;
        static ServerWorlds serverWorlds;
        static ServerWorldFixNpcInfos serverWorldFixNpcInfos;
        static void Main(string[] args)
        {
            npcById = new Dictionary<int, NpcTemplate>();
            worldsByName = new Dictionary<string, WorldMapData>();
            zones = new Dictionary<string, ClientZones>();
            Dictionary<int, List<Spot>> npcInfos = new Dictionary<int, List<Spot>>();
            XmlSerializer ser;
            ClientWorld clientWorld;
            ClientZoneMaps clientZoneMaps;
            ClientNpcs clientNpcs;
            using (PakReader pakReader = new PakReader(Path.Combine(_npcsPath, "Npcs.pak")))
            {
                using (var ms = new MemoryStream(pakReader.GetFile("client_npcs_abyss_monster.xml")))
                {
                    ser = new XmlSerializer(typeof(ClientNpcs));
                    clientNpcs = (ClientNpcs)ser.Deserialize(ms);
                    foreach (var npc in clientNpcs.Templates)
                    {
                        npcById.Add(npc.ID, npc);
                    }
                }
                using (var ms = new MemoryStream(pakReader.GetFile("client_npcs_monster.xml")))
                {
                    ser = new XmlSerializer(typeof(ClientNpcs));
                    clientNpcs = (ClientNpcs)ser.Deserialize(ms);
                    foreach (var npc in clientNpcs.Templates)
                    {
                        npcById.Add(npc.ID, npc);
                    }
                }
                using (var ms = new MemoryStream(pakReader.GetFile("client_npcs_npc.xml")))
                {
                    ser = new XmlSerializer(typeof(ClientNpcs));
                    clientNpcs = (ClientNpcs)ser.Deserialize(ms);
                    foreach (var npc in clientNpcs.Templates)
                    {
                        npcById.Add(npc.ID, npc);
                    }
                }
                using (var ms = new MemoryStream(pakReader.GetFile("client_npcs_std_abyss_monster.xml")))
                {
                    ser = new XmlSerializer(typeof(ClientNpcs));
                    clientNpcs = (ClientNpcs)ser.Deserialize(ms);
                    foreach (var npc in clientNpcs.Templates)
                    {
                        npcById.Add(npc.ID, npc);
                    }
                }
                using (var ms = new MemoryStream(pakReader.GetFile("client_npcs_std_monster.xml")))
                {
                    ser = new XmlSerializer(typeof(ClientNpcs));
                    clientNpcs = (ClientNpcs)ser.Deserialize(ms);
                    foreach (var npc in clientNpcs.Templates)
                    {
                        npcById.Add(npc.ID, npc);
                    }
                }
            }
            using (PakReader pakReader = new PakReader(Path.Combine(_worldPath, "World.pak")))
            {
                using (var ms = new MemoryStream(pakReader.GetFile("WorldId.xml")))
                {
                    ser = new XmlSerializer(typeof(ClientWorld));
                    clientWorld = (ClientWorld)ser.Deserialize(ms);
                }
                using (var ms = new MemoryStream(pakReader.GetFile("zonemap.xml")))
                {
                    ser = new XmlSerializer(typeof(ClientZoneMaps));
                    clientZoneMaps = (ClientZoneMaps)ser.Deserialize(ms);
                }
                foreach (var world in clientWorld.WorldDataTemplates)
                {
                    worldsByName.Add(world.Name.ToLower(), world);
                    if (pakReader.Files.ContainsKey($"client_world_{world.Name}.xml"))
                    {
                        using (var ms = new MemoryStream(pakReader.GetFile($"client_world_{world.Name}.xml")))
                        {
                            ser = new XmlSerializer(typeof(ClientZones));
                            zones.Add(world.Name, (ClientZones)ser.Deserialize(ms));
                        }
                    }
                }
            }
            serverWorlds = new ServerWorlds();
            foreach (var world in clientWorld.WorldDataTemplates)
            {
                int size = 4096;
                if(clientZoneMaps.ZoneMaps.SingleOrDefault(z => z.id == world.Id) != default)
                {
                    size = clientZoneMaps.ZoneMaps.SingleOrDefault(z => z.id == world.Id).WorldWidth;
                }
                serverWorlds.Worlds.Add(new ServerWorld
                {
                    Id = world.Id,
                    Name = world.Name,
                    Size = size,
                    MaxUser = world.MaxUser,
                    Prison = world.Prison,
                    PvpOption = world.PvpOption,
                    DuelOption = world.DuelOption,
                    ItemProhibitSetId = world.ItemProhibitSetId,
                    LootingLevel = world.LootingLevel,
                    LootingAuth = world.LootingAuth,
                    RewardRange = world.RewardRange,
                    NoReturnBattlefield = world.NoReturnBattlefield,
                    HiddenTwinCount = world.HiddenTwinCount,
                    BeginnerHiddenTwinCount = world.BeginnerHiddenTwinCount,
                    BeginnerTwinCount = world.BeginnerTwinCount,
                    TwinCount = world.TwinCount,
                    CoolTime = world.CoolTime,
                    UnSummonAtEnter = world.UnSummonAtEnter
                });
            }
            TextWriter writer = new StreamWriter(@"./worlds_template.xml");
            ser = new XmlSerializer(typeof(ServerWorlds));
            ser.Serialize(writer, serverWorlds);
            writer.Close();
            ServerWorldFixNpcInfos serverWorldFixNpcInfos;
            ServerWorldFixNpcInfo serverWorldFixNpcInfo;
            FixNpcInfo fixNpcInfo = null;
            ser = new XmlSerializer(typeof(ServerWorldFixNpcInfos));
            foreach (var npcInfo in npcInfos)
            {
                serverWorldFixNpcInfos = new ServerWorldFixNpcInfos();
                writer = new StreamWriter(@"./" + npcInfo.Key + "_spawns.xml");
                serverWorldFixNpcInfo = new ServerWorldFixNpcInfo();
                serverWorldFixNpcInfo.WorldId = npcInfo.Key;
                serverWorldFixNpcInfo.NpcInfos = new List<FixNpcInfo>();
                var npcs = npcInfo.Value.GroupBy(s => s.NpcId);
                foreach (var npcGroup in npcs)
                {
                    fixNpcInfo = new FixNpcInfo();
                    foreach (var npc in npcGroup)
                    {
                        if (npc.ItemUseArea != null)
                        {
                            fixNpcInfo.ItemUseArea = npc.ItemUseArea;
                        }
                        else
                        {
                            fixNpcInfo.NpcId = (int)npc.NpcId;
                        }
                        fixNpcInfo.Spots.Add(npc);
                    }
                    serverWorldFixNpcInfo.NpcInfos.Add(fixNpcInfo);
                }
                serverWorldFixNpcInfos.ServerWorldFixNpcInfo.Add(serverWorldFixNpcInfo);
                ser.Serialize(writer, serverWorldFixNpcInfos);
                writer.Close();
            }
        }
    }
}
