using System.Collections.Generic;
using System.Xml.Serialization;

namespace GameWorldServer.Model.World.Templates.Spawns
{
    public class TerritorySpawns
    {
        [XmlElement("territory")]
        public List<TerritorySpawn> Territories;
        public void PostDeserialize()
        {
            foreach (var territory in Territories)
            {
                territory.PostDeserialize();
            }
        }
    }
}
