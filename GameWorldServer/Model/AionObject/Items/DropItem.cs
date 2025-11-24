using System;
using System.Diagnostics.CodeAnalysis;

namespace GameWorldServer.Model.AionObject.Items
{
    public class DropItem : IComparable<DropItem>
    {
        #region Variables
        protected byte m_index;
        protected uint[] m_playerIds;
        protected int m_itemId;
        protected uint m_count;
        protected bool m_questItem;
        #endregion
        #region Properties
        public byte Index => m_index;
        public bool ContainsPlayer(uint playerId) => Array.Exists(m_playerIds, p => p == playerId);
        public bool IsFree => (m_playerIds?.Length ?? 0) == 0;
        public int ItemId => m_itemId;
        public uint Count => m_count;
        public bool QuestItem => m_questItem;
        #endregion
        public DropItem(byte index, int itemId, uint count = 1, bool questItem = false, params uint[] playerIds)
        {
            m_index = index;
            m_itemId = itemId;
            m_count = count;
            m_questItem = questItem;
            m_playerIds = playerIds;
        }

        public int CompareTo([AllowNull] DropItem other)
        {
            return m_index.CompareTo(other.m_index);
        }

        public override bool Equals(object obj)
        {
            return obj is DropItem item &&
                   m_index == item.m_index;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(m_index);
        }
    }
}
