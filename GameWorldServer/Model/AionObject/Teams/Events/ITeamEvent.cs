namespace GameWorldServer.Model.AionObject.Teams.Events
{
    public interface ITeamEvent
    {
        public void HandleEvent();
        public bool CheckCondition();
    }
}
