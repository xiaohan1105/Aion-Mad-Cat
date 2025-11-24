using GameWorldServer.Model.AionObject.VisibleObjects.Controllers;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs;
using GameWorldServer.Model.AionObject.VisibleObjects.Pets.Controllers.Move;
using GameWorldServer.Model.World.Services;
using GameWorldServer.Network.Aion.Server;
using System;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Pets.Controllers
{
    public class PetController : AVisibleObjectController
    {
        #region Variables
        protected DateTime m_spawnedTime;
        protected bool m_autoSell;
        protected bool m_looting;
        protected bool m_buffing;
        #endregion
        #region Properties
        public PetObject PetOwner => (PetObject)m_owner;
        public PetMoveController PetMoveController => m_moveController as PetMoveController;
        public bool AutoSell => m_autoSell;
        public bool Looting => m_looting;
        public bool Buffing => m_buffing;
        #endregion
        public PetController(VisibleNearbyList nearbyList) : base(nearbyList, new PetMoveController())
        {

        }
        #region Events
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
        private void OnAddedDopingItem(int itemId, int slot)
        {
            PetOwner.Master.SendPacket(SP_Pet.CreateDopingAddItem(itemId, slot));
        }
        private void OnRemovedDopingItem(int slot)
        {
            PetOwner.Master.SendPacket(SP_Pet.CreateDopingRemoveItem(slot));
        }
        public void OnDopingItem(int itemId)
        {
            PetOwner.Master.SendPacket(SP_Pet.CreateDopingUseItem(itemId));
        }
        public void OnLooting(bool looting)
        {
            m_looting = looting;
        }
        #endregion
        #region Actions
        public void AddDopingItem(int itemId, int slot)
        {
            //uint old = PetOwner.GetDopingItem(slot);
            //if (old != 0) RemoveDopingItem(slot);
            PetOwner.ChangeDoping(itemId, slot);
            OnAddedDopingItem(itemId, slot);
        }
        public void RemoveDopingItem(int slot)
        {
            PetOwner.ChangeDoping(0, slot);
            OnRemovedDopingItem(slot);
        }
        public void MoveDopingItem(int slot1, int slot2)
        {
            int item1 = PetOwner.GetDopingItem(slot1);
            int item2 = PetOwner.GetDopingItem(slot2);
            AddDopingItem(item1, slot2);
            AddDopingItem(item2, slot1);
        }
        public void ChangeName(string name)
        {
            PetOwner.ChangeName(name);
            PetOwner.Master.SendPacket(SP_Pet.CreateRename(PetOwner));
        }
        public void AutoLoot(NpcObject dropedNpc)
        {
            PetOwner.Master.SendPacket(SP_Pet.CreateLooting(PetOwner, dropedNpc.ObjectId, true));
            byte i;
            for (i = 0; i < dropedNpc.RegistedDropItems.Length; i++)
            {
                dropedNpc.NpcController.OnLootPlayer(PetOwner.Master, i);
            }
            if (i > 0) PetOwner.Master.SendPacket(SP_Pet.CreateLooting(PetOwner, dropedNpc.ObjectId));
        }
        #endregion
    }
}
