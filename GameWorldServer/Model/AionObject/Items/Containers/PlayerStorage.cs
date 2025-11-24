using GameWorldServer.Model.AionObject.Items.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using System.Collections.Generic;

namespace GameWorldServer.Model.AionObject.Items.Containers
{
    public class PlayerStorage : Storage
    {
        #region Variables
        protected readonly byte m_limit;
        protected readonly byte m_rowLenght;
        #endregion
        #region Properties
        public byte Limit => m_limit;
        public override ushort Size => (ushort)(m_limit + (m_cubeLevel + 1) * m_rowLenght);
        #endregion
        public PlayerStorage(PlayerObject owner, IEnumerable<ItemObject> items, StorageType storageType, byte cubeLevel = 0) : base(owner, storageType, cubeLevel)
        {
            m_limit = storageType.GetLimit();
            m_rowLenght = storageType.GetRowLenght();
            ItemObject existItem;
            foreach (var item in items)
            {
                if (item.StorageType == storageType)
                {
                    if (item.Slot == -1 && !item.Equiped && !item.Template.IsKinah)
                    {
                        item.Slot = LookupSlotFor(item.TemplateId, out existItem);
                        if (existItem != null)
                        {
                            existItem.Count += (existItem.Template.MaxStackCount - existItem.Count);
                            item.Count -= (existItem.Template.MaxStackCount - existItem.Count);
                        }
                    }
                    m_items.TryAdd(item.ObjectId, item);
                }
            }
        }
    }
}
