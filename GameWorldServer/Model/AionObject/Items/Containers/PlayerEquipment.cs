using GameWorldServer.Model.AionObject.Items.Enums;
using GameWorldServer.Model.AionObject.Items.Requests;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Network.Aion.Server;
using System;
using System.Collections.Generic;
using System.Linq;

namespace GameWorldServer.Model.AionObject.Items.Containers
{
    public class PlayerEquipment
    {
        #region Variables
        protected PlayerObject m_owner;
        protected SortedDictionary<EquipmentSlot, ItemObject> m_equipedItems;
        #endregion
        #region Properties
        public IEnumerable<ItemObject> Items => m_equipedItems.Values;
        public IEnumerable<ItemObject> AppearanceItems => m_equipedItems.Values.Where(i => !i.EquipSlot.IsStigma() && !i.EquipSlot.IsEstima());
        public IEnumerable<ItemObject> StigmaItems => GetItems(EquipmentSlot.Stigmas);
        public IEnumerable<ItemObject> EstimaItems => GetItems(EquipmentSlot.Estimas);
        public ItemObject MainHandWeapon => !m_equipedItems.ContainsKey(EquipmentSlot.MainHand) ? GetItem(EquipmentSlot.EitherHand) : GetItem(EquipmentSlot.MainHand);
        public ItemObject SubHandWeapon => GetItem(EquipmentSlot.SubHand)?.Template.IsWeapon ?? false ? GetItem(EquipmentSlot.SubHand) : GetItem(EquipmentSlot.EitherHand)?.Template.IsWeapon ?? false ? GetItem(EquipmentSlot.EitherHand) : null;
        public bool DualWeaponEquiped
        {
            get
            {
                var mainWeapon = MainHandWeapon?.Template.WeaponType ?? WeaponType.NoWeapon;
                var subWeapon = SubHandWeapon?.Template.WeaponType ?? WeaponType.NoWeapon;

                return mainWeapon != WeaponType.NoWeapon && subWeapon != WeaponType.NoWeapon && mainWeapon != subWeapon && mainWeapon.PossibleDual() && subWeapon.PossibleDual();
            }
        }
        public IEnumerable<ItemObject> MainSubHandWeapon => GetItems(EquipmentSlot.EitherHand);
        public bool HasShield => GetItem(EquipmentSlot.SubHand)?.Template.IsShield ?? false;
        public ItemObject Shield => GetItem(EquipmentSlot.SubHand)?.Template.IsShield ?? false ? GetItem(EquipmentSlot.SubHand) : null;
        public int EstimaPoint => GetItems(EquipmentSlot.Estimas).Sum(e => e.Template.EnchantCpstoneTemplate?.GetLevel(e.EnchantLevel) ?? 0);
        #endregion
        public PlayerEquipment(PlayerObject owner, IEnumerable<ItemObject> items)
        {
            m_owner = owner;
            m_equipedItems = new SortedDictionary<EquipmentSlot, ItemObject>(items.Where(i => i.Equiped).ToDictionary(i => i.EquipSlot));
        }
        public ItemObject GetItem(EquipmentSlot slot)
        {
            return m_equipedItems.ContainsKey(slot) ? m_equipedItems[slot] : null;
        }
        public IEnumerable<ItemObject> GetItems(EquipmentSlot slots)
        {
            List<ItemObject> slotItems = new List<ItemObject>();
            foreach (EquipmentSlot slotType in Enum.GetValues(typeof(EquipmentSlot)))
            {
                if (slots.HasFlag(slotType) && m_equipedItems.ContainsKey(slotType))
                {
                    slotItems.Add(m_equipedItems[slotType]);
                }
            }
            return slotItems;
        }
        public byte GetCount(EquipmentSlot slots) => (byte)m_equipedItems.Values.Count(i => i.EquipSlot.HasFlag(slots));
        public bool Contains(EquipmentSlot slot) => m_equipedItems.ContainsKey(slot);
        public bool Contains(uint itemId)
        {
            return m_equipedItems.Any(i => i.Value.TemplateId == itemId);
        }
        public bool Contains(string itemName)
        {
            return m_equipedItems.Any(i => i.Value.Name == itemName);
        }

        public ItemObject GetStigmaBySkill(string skillGroupName) => m_equipedItems.Values.FirstOrDefault(i => i.EquipSlot.IsStigma() && (i.Template.GainSkillGroup1 == skillGroupName || i.Template.GainSkillGroup2 == skillGroupName));

        public bool EquipItem(ItemObject itemObject, EquipmentSlot slot)
        {
            if (itemObject == null) return false;

            List<SP_SystemMessage> errodMessages;
            if (!itemObject.ValidEquip(m_owner, out errodMessages))
            {
                foreach (var message in errodMessages)
                {
                    m_owner.PlayerController.DisplaySystemMessage(message);
                }
                return false;
            }

            if (itemObject.Template.SoulBind && !itemObject.SoulBound)
            {
                SoulBindItem(itemObject, slot);
                return true;
            }

            HashSet<EquipmentSlot> unequipSlots = new HashSet<EquipmentSlot>(2);

            if (slot.IsSymmetricSlot())
                Array.ForEach(slot.GetSymmetricPartSlots(), s => unequipSlots.Add(s));
            if (slot.IsSymmetricPartSlot())
                unequipSlots.Add(slot.GetSymmetricSlot());

            unequipSlots.Add(slot);

            foreach (var part in unequipSlots)
            {
                if (m_equipedItems.ContainsKey(part) && !UnEquipItem(m_equipedItems[part], false, false))
                    return false;
            }

            itemObject.EquipSlot = slot;//todo stigma price
            m_equipedItems.Add(slot, itemObject);

            m_owner.PlayerController.OnEquipItem(itemObject, true, true);

            return true;
        }

        public bool UnEquipItem(ItemObject itemObject, bool updateAppearance = true, bool statsPack = true)
        {
            if (!m_equipedItems.ContainsKey(itemObject.EquipSlot)) return false;
            if (!m_equipedItems.Remove(itemObject.EquipSlot, out itemObject)) return false;

            EquipmentSlot oldSlot = itemObject.EquipSlot;

            itemObject.EquipSlot = EquipmentSlot.None;

            m_owner.PlayerController.OnUnEquipItem(itemObject, oldSlot, updateAppearance, statsPack);

            return true;
        }

        private void SoulBindItem(ItemObject itemObject, EquipmentSlot slot)
        {
            if (!m_owner.PlayerController.Request(SP_QuestionDialog.STR_SOUL_BOUND_ITEM_DO_YOU_WANT_SOUL_BOUND, new ItemSoulBindRequest(m_owner, itemObject, slot), 0, new DescriptionId(itemObject.Template.Description.AionId)))
            {
                m_owner.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_SOUL_BOUND_CLOSE_OTHER_MSG_BOX_AND_RETRY);
            }
        }
    }
}
