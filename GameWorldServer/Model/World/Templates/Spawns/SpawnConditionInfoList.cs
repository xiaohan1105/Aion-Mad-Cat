using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace GameWorldServer.Model.World.Templates.Spawns
{
    public class SpawnConditionInfoList
    {
        [XmlElement("condition_info")]
        public List<SpawnConditionInfo> Infos;
        [XmlIgnore]
        public TerritorySpawn Territory;
        public void PostDeserialize(TerritorySpawn territory)
        {
            Territory = territory;
            foreach (var info in Infos)
            {
                info.PostDeserialize(territory);
            }
        }
        public override bool Equals(object obj)
        {
            return obj is SpawnConditionInfoList list &&
                   EqualityComparer<TerritorySpawn>.Default.Equals(Territory, list.Territory);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Territory);
        }
    }
}
