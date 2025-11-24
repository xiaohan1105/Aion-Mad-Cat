using Common.Utilities;
using GameWorldServer.Model.AionObject.VisibleObjects;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace GameWorldServer.Model.World.Templates.Spawns
{
    public class SpawnLocation : LocationTemplate
    {
        [XmlAttribute("select_prob")]
        public int SelectProb = 10000;//TODO party and normal npcs
        [XmlAttribute("default")]
        public bool Default = false;
        [XmlElement("sensory_area")]
        public SensoryArea SensoryArea;//TODO Direct sensory area
        [XmlElement("ai_name")]
        public string AiName;
        [XmlElement("abyss_related_race")]
        public Race AbyssRelatedRace = Race.All;
        [XmlElement("abyss_owner_grade")]
        public AbyssOwnerGrade OwnerGrade;
        [XmlElement("spawn_time")]
        public int SpawnTime;
        [XmlElement("spawn_time_ex")]
        public int SpawnTimeEx;
        [XmlElement("initial_spawn_time")]
        public int InitialSpawnTime;
        [XmlElement("initial_spawn_time_ex")]
        public int InitialSpawnTimeEx;
        [XmlElement("initial_spawn_count")]
        public int InitialSpawnCount;
        [XmlElement("idle_live_range")]
        public int IdleLiveRange;
        [XmlElement("despawn_at_attack_state")]
        public bool DespawnAtAttackState;
        [XmlIgnore]
        public HashSet<VisibleObject> VisibleObjects;
        [XmlIgnore]
        public TerritorySpawn Territory;
        public virtual void PostDeserialize(TerritorySpawn territory)
        {
            PostDeserialize();
            Territory = territory;
            AiName = Utility.Normalize(AiName);
            VisibleObjects = new HashSet<VisibleObject>();
        }
    }
}
