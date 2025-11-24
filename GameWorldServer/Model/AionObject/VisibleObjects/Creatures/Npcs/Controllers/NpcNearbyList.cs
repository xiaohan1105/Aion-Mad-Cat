using System.Collections.Generic;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs.Controllers
{
    public class NpcNearbyList : CreatureAwareNearbyList
    {
        protected List<uint> m_sensoryAreaObjects;

        public NpcNearbyList() : base()
        {
            m_sensoryAreaObjects = new List<uint>();
        }
        public bool IsInSensoryArea(uint objectId) => m_sensoryAreaObjects.Contains(objectId);
        public void AddSensoryArea(uint objectId) => m_sensoryAreaObjects.Add(objectId);
        public void RemoveSensoryArea(uint objectId) { /*if (IsInSensoryArea(objectId)) m_sensoryAreaObjects.Remove(objectId);*/ }

        public override bool Remove(uint objectId)
        {
            bool result = base.Remove(objectId);
            //if (result)
                //RemoveSensoryArea(objectId);TODO
            return result;
        }

        public override void DoUpdate()
        {
            if (m_owner.WorldPosition.LevelRegion?.IsActive ?? false)
                base.DoUpdate();
            else
                ClearList();
        }
    }
}
