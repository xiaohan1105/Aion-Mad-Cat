using GameWorldServer.Model.AionObject.Teams.Party.Enums;
using GameWorldServer.Model.AionObject.Teams.Party.Events;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;

namespace GameWorldServer.Tasks.Manager
{
    public sealed class TeamMoveTaskManager : AFIFOPeriodicTaskManager<PlayerObject>
    {
        static TeamMoveTaskManager _instance = null;
        static readonly object _padlock = new object();
        public static TeamMoveTaskManager Instance
        {
            get
            {
                lock (_padlock)
                {
                    if (_instance == null)
                    {
                        _instance = new TeamMoveTaskManager();
                    }
                    return _instance;
                }
            }
        }
        public TeamMoveTaskManager() : base(2000)
        {

        }

        protected override void CallTask(PlayerObject player)
        {
            player.PlayerParty?.OnEvent(new PlayerPartyUpdateEvent(player.PlayerParty, player, PlayerPartyEvent.Movement));
        }
    }
}
