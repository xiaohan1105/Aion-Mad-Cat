using System.Collections;
using System.Collections.Generic;

namespace Common.Utilities.Collections
{
    public class UniqueList<T> : IList<T>
    {
        #region Variables
        protected List<T> m_items = new List<T>();
        protected FuncEqualityComparer<T> m_equalityComparer;
        #endregion
        #region Constructors
        public UniqueList() : this(null, FuncEqualityComparer<T>.Default())
        {

        }
        public UniqueList(IEnumerable<T> collection) : this(collection, FuncEqualityComparer<T>.Default())
        {

        }
        public UniqueList(FuncEqualityComparer<T> equalityComparer) : this (null, equalityComparer)
        {

        }
        public UniqueList(IEnumerable<T> collection, FuncEqualityComparer<T> equalityComparer)
        {
            if (collection != null)
                m_items = new List<T>(collection);
            else
                m_items = new List<T>();
            m_equalityComparer = equalityComparer;
        }
        #endregion
        public T this[int index] { get => m_items[index]; set => m_items[index] = value; }

        public int Count => m_items.Count;

        public bool IsReadOnly => false;

        public void Add(T item)
        {
            T existItem;
            if (Contains(item, out existItem))
            {
                m_items.Add(item);
                m_items.Remove(existItem);
            }
            else
            {
                m_items.Add(item);
            }
        }

        public void Clear()
        {
            m_items.Clear();
        }

        public bool Contains(T item)
        {
            foreach (var itemObj in m_items)
            {
                if (m_equalityComparer.Equals(item, itemObj)) return true;
            }
            return false;
        }

        public bool Contains(T item, out T existItem)
        {
            foreach (var itemObj in m_items)
            {
                if (m_equalityComparer.Equals(item, itemObj))
                {
                    existItem = itemObj;
                    return true;
                }
            }
            existItem = default;
            return false;
        }

        public void CopyTo(T[] array, int arrayIndex)
        {
            m_items.CopyTo(array, arrayIndex);
        }

        public IEnumerator<T> GetEnumerator()
        {
            return m_items.GetEnumerator();
        }

        public int IndexOf(T item)
        {
            return m_items.IndexOf(item);
        }

        public void Insert(int index, T item)
        {
            if (!Contains(item))
            {
                m_items.Insert(index, item);
            }
        }

        public bool Remove(T item)
        {
            return m_items.Remove(item);
        }

        public void RemoveAt(int index)
        {
            m_items.RemoveAt(index);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return m_items.GetEnumerator();
        }
    }
}
