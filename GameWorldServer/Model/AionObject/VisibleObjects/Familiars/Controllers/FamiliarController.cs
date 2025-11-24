using GameWorldServer.Model.AionObject.VisibleObjects.Controllers;
using GameWorldServer.Model.AionObject.VisibleObjects.Controllers.Observer;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs;
using GameWorldServer.Model.AionObject.VisibleObjects.Familiars.Templates;
using GameWorldServer.Network.Aion.Server;
using System.Collections.Generic;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Familiars.Controllers
{
    public class FamiliarController : AVisibleObjectController
    {
        #region Variables
        protected bool m_looting;
        protected bool m_buffing;
        protected HashSet<ActionObserver> m_observers;
        #endregion
        #region Properties
        public FamiliarObject FamiliarOwner => (FamiliarObject)m_owner;
        public bool Looting => m_looting;
        public bool Buffing => m_buffing;
        #endregion

        public FamiliarController(VisibleNearbyList nearbyList) : base(nearbyList, new VisibleObjectMoveController())
        {
            m_observers = new HashSet<ActionObserver>();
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
        public override void OnEnterLevel()
        {
            FamiliarOwner.Master.PlayerController.OnSpawnActiveFamiliar();
        }
        public void OnUpdateGrowth()
        {
            FamiliarOwner.Master.PlayerController.OnUpdateFamiliarGrowthPoint(FamiliarOwner);
        }
        private void OnAddedDopingItem(int itemId, int slot)
        {
            FamiliarOwner.Master.SendPacket(SP_Familiars.CreateDopingAddItem(FamiliarOwner, itemId, slot));
        }
        private void OnRemovedDopingItem(int slot)
        {
            FamiliarOwner.Master.SendPacket(SP_Familiars.CreateDopingRemoveItem(FamiliarOwner, slot));
        }
        private void OnMoveDopingItem(int slot1, int slot2)
        {
            FamiliarOwner.Master.SendPacket(SP_Familiars.CreateDopingMoveItem(FamiliarOwner, slot1, slot2));
        }
        public void OnDopingItem(int itemId, int slot)
        {
            FamiliarOwner.Master.SendPacket(SP_Familiars.CreateDopingUseItem(FamiliarOwner, itemId, slot));
        }
        public void OnUpdateDopingItem(int slot)
        {
            FamiliarOwner.Master.SendPacket(SP_Familiars.CreateUpdateDopingUseItem(FamiliarOwner, slot));
        }
        private void OnUpdatedTemplate()
        {
            FamiliarOwner.Master.PlayerController.OnUpdatedFamiliarTemplate(FamiliarOwner);
        }
        private void OnTriggedLoot()
        {
            FamiliarOwner.Master.SendPacket(SP_Familiars.CreateLooting(FamiliarOwner));
        }
        #endregion
        #region Actions
        public void Summon()
        {
            Delete();
            FamiliarOwner.Master.FamiliarList.ActiveFailiar = FamiliarOwner;
            FamiliarOwner.ApplyBonus();
            AddObserversToMaster();
            FamiliarOwner.Master.PlayerController.OnSpawnActiveFamiliar();
        }
        public override void Delete()
        {
            FamiliarOwner.UnapplyBonus();
            RemoveObserversFromMaster();
            FamiliarOwner.Master.PlayerController.OnDespawnActiveFamiliar();
            FamiliarOwner.Master.FamiliarList.ActiveFailiar = null;
        }
        public void AddDopingItem(int itemId, int slot)
        {
            //uint old = PetOwner.GetDopingItem(slot);
            //if (old != 0) RemoveDopingItem(slot);
            FamiliarOwner.ChangeDoping(itemId, slot);
            OnAddedDopingItem(itemId, slot);
        }

        public void RemoveDopingItem(int slot)
        {
            FamiliarOwner.ChangeDoping(0, slot);
            OnRemovedDopingItem(slot);
        }
        public void MoveDopingItem(int slot1, int slot2)
        {
            int item1 = FamiliarOwner.GetDopingItem(slot1);
            int item2 = FamiliarOwner.GetDopingItem(slot2);
            FamiliarOwner.ChangeDoping(item2, slot1);
            FamiliarOwner.ChangeDoping(item1, slot2);
            OnMoveDopingItem(slot1, slot2);
        }

        public void ChangeName(string name)
        {
            FamiliarOwner.ChangeName(name);
            FamiliarOwner.Master.PlayerController.OnRenameFamiliar(FamiliarOwner);
        }
        public void Lock(bool locked)
        {
            FamiliarOwner.Locked = locked;
            FamiliarOwner.Master.PlayerController.OnLockFamiliar(FamiliarOwner);
        }
        public void UpdateTemplate(FamiliarTemplate newTemplate)
        {
            FamiliarOwner.ChangeTemplate(newTemplate);
            OnUpdatedTemplate();
        }

        public void TriggerLoot()
        {
            m_looting = !m_looting;
            OnTriggedLoot();
        }

        public void AutoLoot(NpcObject dropedNpc)
        {
            FamiliarOwner.Master.SendPacket(SP_Familiars.CreateLootingNpc(dropedNpc.ObjectId, true));
            byte i;
            for (i = 0; i < dropedNpc.RegistedDropItems.Length; i++)
            {
                dropedNpc.NpcController.OnLootPlayer(FamiliarOwner.Master, i);
            }
            if (i > 0) FamiliarOwner.Master.SendPacket(SP_Familiars.CreateLootingNpc(dropedNpc.ObjectId));
        }

        public void AddObserver(ActionObserver actionObserver)
        {
            m_observers.Add(actionObserver);
        }
        private void AddObserversToMaster()
        {
            foreach (var observer in m_observers)
            {
                FamiliarOwner.Master.ObserverController.AddObserver(observer);
            }
        }
        private void RemoveObserversFromMaster()
        {
            foreach (var observer in m_observers)
            {
                FamiliarOwner.Master.ObserverController.RemoveObserver(observer);
            }
            m_observers.Clear();
        }
        #endregion
    }
}
