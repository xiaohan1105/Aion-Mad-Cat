using GameWorldServer.Model.AionObject.Teams.Members;
using System.Collections.Generic;

namespace GameWorldServer.Model.AionObject.Teams
{
    public interface ITeam<M, TM> where TM : ITeamMember<M>
    {
        public uint TeamId { get; }
        public TM GetMember(uint objectId);
        public bool ContainsMember(uint objectId);
        public void AddMember(TM member);
        public TM RemoveMember(uint objectId);
        public IEnumerable<TM> Members { get; }
    }
}
