using System.Collections.Generic;
using System.Xml.Serialization;

namespace GameWorldServer.Model.World.Templates.Spawns
{
    public class PartyNpcSpawnPoint : SpawnLocation
    {
        [XmlElement("members")]
        public List<PartyMemberLocation> MembersInfos;

        public override void PostDeserialize(TerritorySpawn territory)
        {
            base.PostDeserialize(territory);
            foreach (var member in MembersInfos)
            {
                member.PostDeserialize();
                member.PostDeserialize(this);
            }
        }
    }
}
