using GameWorldServer.Model.AionObject.VisibleObjects.Controllers;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players
{
    public class PlayerAwareNearbyList : VisibleNearbyList
    {
        protected override bool IsAwareOf(VisibleObject visibleObject) => visibleObject is PlayerObject;
        public PlayerAwareNearbyList() : base()
        {

        }
    }
}
