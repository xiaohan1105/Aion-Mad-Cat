using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace GameWorldServer.Model.World.Templates.Spawns
{
    public class SpawnConditionInfo
    {
        [XmlElement("condition")]
        public SpawnCondition ConditionParam;
        [XmlElement("spawn_group_list")]
        public List<SpawnGroupList> SpawnGroups;
        public void PostDeserialize(TerritorySpawn territory)
        {
            ConditionParam.PostDeserialize();
            foreach (var group in SpawnGroups)
            {
                group.PostDeserialize(territory);
            }
        }
    }
}
