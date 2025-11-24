using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Common.Utilities.Collections
{
    public class RandomList<T>
    {
        #region Variables
        protected List<RandomNode<T>> m_objects;
        protected int m_totalRate;
        #endregion
        #region Properties
        public int Count => m_objects.Count;
        public T Select => Chance(m_totalRate);
        #endregion
        public RandomList()
        {
            m_objects = new List<RandomNode<T>>();
        }
        public void Add(T value, int rate)
        {
            if (value == null || rate <= 0) return;
            m_objects.Add(new RandomNode<T>(value, rate));
            m_totalRate += rate;

            m_objects.Sort();
        }
        public T Chance(int maxRate)
        {
            if (maxRate <= 0) return default;

            int rate = Utility.Random.Next(maxRate);
            int rateSum = 0;
            foreach (var item in m_objects)
            {
                if ((rateSum += item.Rate) > rate) return item.Object;
            }
            return default;
        }
        protected class RandomNode<E> : IComparable<RandomNode<E>>
        {
            #region Variables
            protected E m_object;
            protected int m_rate;
            #endregion
            #region Properties
            public E Object => m_object;
            public int Rate => m_rate;
            #endregion
            public RandomNode(E @object, int rate)
            {
                m_object = @object;
                m_rate = rate;
            }

            public int CompareTo([AllowNull] RandomNode<E> other)
            {
                return m_rate.CompareTo(other.Rate);
            }
        }
    }
}
