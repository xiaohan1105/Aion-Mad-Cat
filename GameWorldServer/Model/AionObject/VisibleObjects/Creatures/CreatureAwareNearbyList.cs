using GameWorldServer.Model.AionObject.VisibleObjects.Controllers;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures
{
    public class CreatureAwareNearbyList : VisibleNearbyList
    {
        protected override bool IsAwareOf(VisibleObject visibleObject) => visibleObject is ACreatureObject;
        public CreatureAwareNearbyList() : base()
        {
            
        }
    }
}
