using System;
using System.Collections.Generic;

namespace Common.Utilities
{
    public class FuncEqualityComparer<T> : IEqualityComparer<T>
    {
        public static FuncEqualityComparer<T> Default()
        {
            return new FuncEqualityComparer<T>((a, b) => a.Equals(b));
        }


        public Func<T, T, bool> Comparer { get; set; }

        public FuncEqualityComparer(Func<T, T, bool> comparer)
        {
            Comparer = comparer;
        } // EqualityComparer

        public bool Equals(T x, T y)
        {
            return Comparer(x, y);
        } // Equals

        public int GetHashCode(T value)
        {
            return value.GetHashCode();
        } // GetHashCode

    } // EqualityComparer
}
