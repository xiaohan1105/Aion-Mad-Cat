namespace GameWorldServer.Model.AionObject.Teams.Members
{
    public interface ITeamMember<M>
    {
        public uint ObjectId { get; }
        public string Name { get; }
        public M Object { get; }
    }
}
