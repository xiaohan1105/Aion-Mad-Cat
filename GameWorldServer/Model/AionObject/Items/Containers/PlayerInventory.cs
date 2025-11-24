using GameWorldServer.Model.AionObject.Items.Enums;
using GameWorldServer.Model.AionObject.Items.Templates;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Tasks.Manager;
using System;
using System.Collections.Generic;

namespace GameWorldServer.Model.AionObject.Items.Containers
{
    public class PlayerInventory : PlayerStorage
    {
        #region Variables
        protected PlayerEquipment m_equipment;
        protected Dictionary<short, ItemUseDelay> m_itemDelays;
        #endregion
        #region Properties
        public PlayerEquipment Equipment => m_equipment;
        public IEnumerable<ItemUseDelay> ItemDelays => m_itemDelays.Values;
        #endregion
        public PlayerInventory(PlayerObject owner, IEnumerable<ItemObject> items, byte cubeLevel) : base(owner, items, StorageType.Cube, cubeLevel)
        {
            foreach (var item in items) item.ApplyBonus(owner, true);
            m_equipment = new PlayerEquipment(owner, items);
            m_itemDelays = new Dictionary<short, ItemUseDelay>();
        }
        public void SetDelay(ItemTemplate template, DateTime endTime)
        {
            if (!m_itemDelays.ContainsKey(template.UseDelayTypeId))
            {
                m_itemDelays.TryAdd(template.UseDelayTypeId, new ItemUseDelay(m_owner, template, endTime));
                return;
            }
            m_itemDelays[template.UseDelayTypeId].Cooltime = endTime;
        }
        public bool RemoveDelay(short delayId)
        {
            return m_itemDelays.Remove(delayId, out _);
        }
        public bool IsDisabled(short delayId)
        {
            if (!m_itemDelays.ContainsKey(delayId)) return false;

            if (m_itemDelays[delayId].Cooltime > DateTime.Now) return true;

            return false;
        }
    }
}
