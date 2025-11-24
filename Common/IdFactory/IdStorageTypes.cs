using System;
using System.Collections.Generic;
using System.Text;

namespace Common.IdFactory
{
    public abstract class IdStorageTypes<T> where T : Enum
    {
        public abstract IEnumerable<IdStorageType<T>> Types { get; }
    }
    public class IdStorageType<T> where T : Enum
    {
        public string Name { get; }
        public int MinId { get; }
        public int MaxId { get; }
        public T Type { get; }

        public IdStorageType(T type, string name, int minId, int maxId)
        {
            Type = type;
            Name = name;
            MinId = minId;
            MaxId = maxId;
        }
    }
}
