using System.Collections.Generic;
using System.Xml.Serialization;

namespace GameWorldServer.Model.World.Templates.Spawns
{
    public class HarvestSpawns
    {
        [XmlElement("territory")]
        public List<TerritorySpawn> Territories;
    }
}
