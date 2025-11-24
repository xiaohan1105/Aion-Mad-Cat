using Common.Utilities;
using GameWorldServer.Config.Model;
using GameWorldServer.Data;
using GameWorldServer.Model.Abyss;
using GameWorldServer.Model.Abyss.Artifact;
using GameWorldServer.Model.Abyss.Enums;
using GameWorldServer.Model.Abyss.Services;
using GameWorldServer.Model.Quests.Templates;
using GameWorldServer.Model.World.Level.Factories;
using GameWorldServer.Model.World.Services;
using GameWorldServer.Model.World.Templates;
using GameWorldServer.World.Level;
using GeoEngineCore.Models;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;

namespace GameWorldServer.Model.World
{
    public class WorldMap
    {
        public readonly WorldIdTemplate WorldIdTemplate;
        public readonly WorldTemplate WorldTemplate;
        public readonly WorldGeo WorldMapGeo;
        public readonly List<GameQuestTemplate> WorldQuests;
        public ConcurrentDictionary<uint, LevelInstance> LevelInstances { get; private set; }
        protected Dictionary<int, AbyssInfo> m_abyssInfos;
        public Dictionary<int, AbyssInfo> AbyssInfos => m_abyssInfos;
        uint m_instanceIdReference = 0;
        static object padlock = new object();
        public uint NextInstanceId { get { lock (padlock) { return m_instanceIdReference++; } } }
        public uint ChannelCount
        {
            get
            {
                uint twinCount = (uint)(WorldIdTemplate.TwinCount + WorldIdTemplate.HiddenTwinCount);
                if (twinCount == 0 && !WorldIdTemplate.IsInstance)
                {
                    twinCount = 1;
                }
                return (uint)(twinCount + WorldIdTemplate.BeginnerTwinCount + WorldIdTemplate.BeginnerHiddenTwinCount);
            }
        }
        public ushort WorldSize => WorldIdTemplate.Size;
        public int WorldId => WorldIdTemplate.Id;
        public WorldMap(WorldIdTemplate worldDataTemplate, WorldGeo worldMapGeo)
        {
            if (DataManager.Instance.WorldTemplates.Contains(Utility.Normalize(worldDataTemplate.Name)))
            {
                WorldTemplate = DataManager.Instance.WorldTemplates[Utility.Normalize(worldDataTemplate.Name)];
            }
            WorldIdTemplate = worldDataTemplate;
            WorldMapGeo = worldMapGeo;
            LevelInstances = new ConcurrentDictionary<uint, LevelInstance>();
            WorldQuests = new List<GameQuestTemplate>();
            m_abyssInfos = new Dictionary<int, AbyssInfo>();
        }
        public void InitializeAbyss()
        {
            var abysss = DataManager.Instance.AbyssTemplates.Values.Where(a => a.World == WorldIdTemplate.Name);
            AbyssInfo abyssInfo;
            foreach (var abyss in abysss)
            {
                switch (abyss.AbyssType)
                {
                    case AbyssType.Castle:
                        abyssInfo = new AbyssInfo(abyss);
                        break;
                    case AbyssType.Artifact:
                        abyssInfo = new ArtifactInfo(DataManager.Instance.ArtifactTemplates.GetTemplateByAbyssId(abyss.Id), abyss);
                        break;
                    default:
                        abyssInfo = new AbyssInfo(abyss);
                        break;
                }
                m_abyssInfos.Add(abyss.Id, abyssInfo);
                AbyssService.Instance.AddAbyss(abyssInfo);
            }
        }
        public void InitializeQuests()
        {
            QuestWorldTemplate questWorld;
            foreach (var quest in DataManager.Instance.QuestTemplates.Values)
            {
                if(quest.Category2 != null && DataManager.Instance.QuestWorlds.Contains(quest.Category2))
                {
                    questWorld = DataManager.Instance.QuestWorlds[quest.Category2];
                    if (questWorld.World1 == WorldIdTemplate.Name)
                        WorldQuests.Add(quest);
                    if (questWorld.World2 == WorldIdTemplate.Name)
                        WorldQuests.Add(quest);
                    if (questWorld.World3 == WorldIdTemplate.Name)
                        WorldQuests.Add(quest);
                    if (questWorld.World4 == WorldIdTemplate.Name)
                        WorldQuests.Add(quest);
                }
            }
        }
        public void GenerateChannels()
        {
            LevelInstance instance;
            foreach (var insta in LevelInstances)
            {
                LevelInstances.TryRemove(insta.Key, out instance);
                instance.Destroy();
            }
            uint count = WorldConfig.Instance.Channels ? ChannelCount : 1;
            for (int i = 0; i < count; i++)
            {
                instance = LevelFactory.CreateLevel(this, NextInstanceId);
                SpawnService.SpawnLevelInstance(instance);
            }
        }
    }
}
