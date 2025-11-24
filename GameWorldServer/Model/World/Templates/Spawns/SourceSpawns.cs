using System.Collections.Generic;
using System.Xml.Serialization;

namespace GameWorldServer.Model.World.Templates.Spawns
{
    public class SourceSpawns
    {
        [XmlElement("source")]
        public List<SpawnLocation> Infos;
        public void PostDeserialize(TerritorySpawn territory)
        {
            foreach (var info in Infos)
            {
                info.PostDeserialize(territory);
            }
        }
    }
}
