using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Common.Utilities
{
    public class FuncComparer<T> : IComparer<T>
    {
        public static FuncEqualityComparer<T> Default()
        {
            return new FuncEqualityComparer<T>((a, b) => a.Equals(b));
        }


        public Func<T, T, int> Comparer { get; set; }

        public FuncComparer(Func<T, T, int> comparer)
        {
            Comparer = comparer;
        }

        public int Compare([AllowNull] T x, [AllowNull] T y)
        {
            return Comparer.Invoke(x, y);
        }
    } 
}
