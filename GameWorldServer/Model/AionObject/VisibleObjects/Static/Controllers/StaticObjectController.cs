using GameWorldServer.Model.AionObject.VisibleObjects.Controllers;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Static.Controllers
{
    public class StaticObjectController : AVisibleObjectController
    {
        #region Properties
        public AStaticObject StaticObject => m_owner as AStaticObject;
        #endregion
        public StaticObjectController(VisibleNearbyList nearbyList) : base(nearbyList, new VisibleObjectMoveController())
        {
        }

        public override void OnAfterSpawn()
        {

        }

        public override void OnBeforeSpawn()
        {

        }

        public override void OnChangeTarget()
        {

        }

        public override void OnLostSeeObject(VisibleObject lostedSeeingObject)
        {

        }

        public override void OnRespawn()
        {

        }

        public override void OnSeeObject(VisibleObject seeingObject)
        {

        }
    }
}
