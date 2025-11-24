using GameWorldServer.Model.AionObject.VisibleObjects.Controllers;
using GameWorldServer.Model.AionObject.VisibleObjects.Static.Controllers;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Sources.Controllers
{
    public abstract class ASourceController : StaticObjectController
    {
        protected ASourceController(VisibleNearbyList nearbyList) : base(nearbyList)
        {

        }
    }
}
