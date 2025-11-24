using System.Xml.Serialization;

namespace GameWorldServer.Model.World.Templates.Spawns
{
    public class SpawnGroup
    {
        [XmlAttribute("select_prob")]
        public int SelectProb;
        [XmlElement("name")]
        public string Name;
        [XmlElement("count")]
        public int Count;
        [XmlElement("initial_spawn_count")]
        public int InitialSpawnCount;
        [XmlElement("npcs")]
        public NpcSpawns NpcInfos;

        public void PostDeserialize(TerritorySpawn territory)
        {
            if (NpcInfos != null)
            {
                foreach (var npc in NpcInfos.Infos)
                {
                    npc.PostDeserialize(territory);
                }
            }
        }
    }
}
