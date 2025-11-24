using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace GameWorldServer.Model.World.Templates.Spawns
{
    public class SpawnGroupList
    {
        [XmlElement("abyss_related_race")]
        public Race AbyssRelatedRace = Race.All;
        [XmlElement("abyss_owner_grade")]
        public AbyssOwnerGrade OwnerGrade;
        [XmlElement("name")]
        public string Name;
        [XmlElement("count")]
        public int Count;
        [XmlElement("initial_spawn_count")]
        public int InitialSpawnCount;
        [XmlElement("spawn_group")]
        public List<SpawnGroup> SpawnGroupInfos;

        public void PostDeserialize(TerritorySpawn territory)
        {
            foreach (var group in SpawnGroupInfos)
            {
                group.PostDeserialize(territory);
            }
        }
    }
}
