using System;
using System.Collections.Generic;
using System.Text;

namespace NavEngine.Collections.Generic
{
    /// <summary>
    /// An interface that defines a class containing a cost associated with the instance.
    /// Used in <see cref="PriorityQueue{T}"/>
    /// </summary>
    public interface IValueWithCost
    {
        /// <summary>
        /// Gets the cost of this instance.
        /// </summary>
        float Cost { get; }
    }
}
