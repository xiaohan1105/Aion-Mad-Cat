using GameWorldServer.Model.AionObject.Items.Actions;
using GameWorldServer.Model.AionObject.VisibleObjects.Controllers.Observer;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Tasks.Manager;
using System;

namespace GameWorldServer.Model.AionObject.Items
{
    public class ItemUseEnv : ICasteable
    {
        #region Variables
        protected PlayerObject m_player;
        protected ItemObject m_usingItem;
        protected ItemObject m_targetItem;
        protected AItemAction m_itemAction;
        protected ActionObserver m_moveObserver;

        protected short m_castAnimationId;
        protected DateTime m_endCastTime;

        protected int m_withPetOrFamiliar;
        protected int m_familiarItemSlot;
        protected bool m_familiarUpdate;
        #endregion
        #region Properties
        public uint ObjectId => m_usingItem.ObjectId;
        public PlayerObject Player => m_player;
        public ItemObject UsingItem => m_usingItem;
        public ItemObject TargetItem => m_targetItem;
        public AItemAction ItemAction => m_itemAction;
        public DateTime EndCastTime => m_endCastTime;
        public short CastAnimationId { get => m_castAnimationId; set => m_castAnimationId = value; }
        public int CastingDelay => m_itemAction.CastingDelay != -1 ? m_itemAction.CastingDelay : m_usingItem.Template.CastingDelay;
        #endregion
        public ItemUseEnv(PlayerObject player, ItemObject useItem, AItemAction action, ItemObject targetItem = null)
        {
            m_player = player;
            m_usingItem = useItem;
            m_itemAction = action;
            m_targetItem = targetItem;
        }
        public ItemUseEnv UseItemWithPet()
        {
            return UseItem(0);
        }
        public ItemUseEnv UseItemWithFamiliar(int itemSlot, bool update = false)
        {
            m_familiarItemSlot = itemSlot;
            m_familiarUpdate = update;
            return UseItem(1);
        }
        public ItemUseEnv UseItem(int withFamiliarOrPet = -1)
        {
            m_withPetOrFamiliar = withFamiliarOrPet;
            //TODO Activation count
            if (m_usingItem.Template.UseDelayTypeId != 0)
            {
                if (m_player.Inventory.IsDisabled(m_usingItem.Template.UseDelayTypeId))
                    return this;
            }
            if (!m_usingItem.ValidUseable(m_player))
            {
                return this;
            }
            if (m_itemAction != null)
            {
                if (m_itemAction.CanAction(this))
                {
                    StartCast();
                }
            }
            return this;
        }
        protected void StartCast()
        {
            if (CastingDelay == 0 || m_itemAction.EndCastOnly || m_withPetOrFamiliar != -1)
            {
                EndCast();
                return;
            }

            m_player.ObserverController.AddObserver(m_moveObserver = ActionObserver.CreateMoveAction(() => CancelCast()));

            m_itemAction.SetStartAnimation(this);

            m_player.CreatureController.OnCasting(this);
            m_endCastTime = DateTime.Now.AddMilliseconds(CastingDelay);
            CastingTaskManager.Instance.Add(this);
        }
        public void CancelCast()
        {
            m_itemAction.CancelAction(this);

            m_itemAction.SetCancelAnimation(this);

            m_player.PlayerController.OnCancelCasting(this);
            CastingTaskManager.Instance.Remove(this);

            m_player.ObserverController.RemoveObserver(m_moveObserver);
        }
        public void EndCast()
        {
            m_itemAction.Action(this);
            m_player.PlayerController.OnUsedItem(this);

            m_itemAction.SetEndAnimation(this);

            m_player.PlayerController.OnEndCasting(this);

            CastingTaskManager.Instance.Remove(this);

            m_player.ObserverController.RemoveObserver(m_moveObserver);

            if (m_usingItem.Template.UseDelayTypeId != 0)
                m_player.Inventory.SetDelay(m_usingItem.Template, DateTime.Now.AddMilliseconds(m_usingItem.Template.UseDelay));

            switch (m_withPetOrFamiliar)
            {
                case 0://Pet
                    m_player.PetList.ActivePet?.PetController.OnDopingItem(m_usingItem.TemplateId);
                    break;
                case 1://Familiar
                    if (m_familiarUpdate)
                        m_player.FamiliarList.ActiveFailiar?.FamiliarController.OnUpdateDopingItem(m_familiarItemSlot);
                    else
                        m_player.FamiliarList.ActiveFailiar?.FamiliarController.OnDopingItem(m_usingItem.TemplateId, m_familiarItemSlot);
                    break;
                default:
                    break;
            }
        }
    }
}
