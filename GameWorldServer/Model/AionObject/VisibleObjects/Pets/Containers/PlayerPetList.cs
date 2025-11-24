using GameWorldServer.Database;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Pets.Containers
{
    public class PlayerPetList
    {
        #region Variables
        protected PlayerObject m_master;
        protected Dictionary<int, PetObject> m_pets;
        protected PetObject m_activePet;
        protected PetObject m_lastPet;
        #endregion
        #region Properties
        public PlayerObject Master => m_master;
        public PetObject ActivePet { get => m_activePet; set => m_activePet = value; }
        public IEnumerable<PetObject> Pets => m_pets.Values;
        public bool Contains(int templateId) => m_pets.ContainsKey(templateId);
        public PetObject this[int templateId] => Contains(templateId) ? m_pets[templateId] : null;
        #endregion
        public PlayerPetList(PlayerObject master, IEnumerable<PetObject> pets)
        {
            m_master = master;
            m_pets = pets.ToDictionary(p => p.ModelId);
            foreach (var pet in m_pets.Values)
            {
                pet.Controller.SetOwner(pet);
                pet.SetMaster(m_master);
            }
        }
        public void Add(PetObject newPet)
        {
            if (!m_pets.TryAdd(newPet.ModelId, newPet)) return;

            GameDbCollection.Instance.Pets.SaveObject(newPet.DBPet);

            m_master.PlayerController.OnAddPet(newPet);
        }

        public void Remove(int petId)
        {
            PetObject petObject;
            if (m_pets.Remove(petId, out petObject))
            {
                GameDbCollection.Instance.Pets.RemoveObject(petObject.DBPet);

                m_master.PlayerController.OnRemovedPet(petObject);
            }
        }
    }
}
