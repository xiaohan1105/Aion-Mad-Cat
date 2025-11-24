using GameWorldServer.Model.AionObject.VisibleObjects.Rides.Templates;

namespace GameWorldServer.Model.AionObject.Items.Actions
{
    public class RideAction : AItemAction
    {
        protected short m_castingDelay;
        protected RideTemplate m_rideTemplate;
        public override int CastingDelay => m_castingDelay;
        public RideAction(RideTemplate rideTemplate, short castingDelay)
        {
            m_rideTemplate = rideTemplate;
            m_castingDelay = castingDelay;
        }
        public override bool CanAction(ItemUseEnv itemUseEnv)
        {//TODO Check in zone can ride
            if (itemUseEnv.Player.PlayerController.OnRide)
            {
                itemUseEnv.Player.PlayerController.LeaveRide();
                return false;
            }
            return true;
        }
        public override void Action(ItemUseEnv itemUseEnv)
        {
            itemUseEnv.Player.PlayerController.Ride(m_rideTemplate);
        }
    }
}
