using System.Collections.Generic;
using System.Xml.Serialization;

namespace GameWorldServer.Model.World.Templates.Spawns
{
    public class NpcSpawns
    {
        [XmlElement("npc")]
        public List<SpawnLocation> Infos;
        [XmlElement("party")]
        public List<PartyNpcSpawnPoint> PartyInfos;
    }
}
