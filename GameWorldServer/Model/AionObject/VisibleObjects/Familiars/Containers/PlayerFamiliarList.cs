using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.AionObject.VisibleObjects.Familiars.Enums;
using System.Collections.Generic;
using System.Linq;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Familiars.Containers
{
    public class PlayerFamiliarList
    {
        #region Variables
        protected PlayerObject m_master;
        protected Dictionary<uint, FamiliarObject> m_familiars;
        protected List<FamiliarObject> m_removedFamiliars;
        protected FamiliarObject m_activeFamiliar;
        #endregion
        #region Properties
        public PlayerObject Master => m_master;
        public FamiliarObject ActiveFailiar { get => m_activeFamiliar; set => m_activeFamiliar = value; }
        public IEnumerable<FamiliarObject> Familiars => m_familiars.Values;
        public List<FamiliarObject> RemovedFamiliars => m_removedFamiliars;
        public int Count => m_familiars.Count;
        public bool Contains(uint objectId) => m_familiars.ContainsKey(objectId);
        public FamiliarObject this[uint objectId] => Contains(objectId) ? m_familiars[objectId] : null;
        #endregion
        public PlayerFamiliarList(PlayerObject master, IEnumerable<FamiliarObject> failiarws)
        {
            m_master = master;
            m_familiars = failiarws.ToDictionary(m => m.ObjectId);
            m_removedFamiliars = new List<FamiliarObject>();
            foreach (var familiar in m_familiars.Values)
            {
                familiar.Controller.SetOwner(familiar);
                familiar.SetMaster(m_master);
            }
        }
        public void Add(FamiliarObject newFamiliar, NewFamiliarType newFamiliarType)
        {
            if (!m_familiars.TryAdd(newFamiliar.ObjectId, newFamiliar)) return;

            m_master.PlayerController.OnAddFamiliar(newFamiliar, newFamiliarType);
        }

        public void Remove(uint familiarObjectId, bool isMaterial)
        {
            FamiliarObject familiarObject;
            if (m_familiars.Remove(familiarObjectId, out familiarObject))
            {
                m_removedFamiliars.Add(familiarObject);

                m_master.PlayerController.OnRemovedFamiliar(familiarObject, isMaterial);
            }
        }
    }
}
