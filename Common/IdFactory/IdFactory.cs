using Common.Startup;
using Common.Startup.Attributes;
using Common.Startup.Enums;
using Common.Utilities.Patterns;
using System;
using System.Collections.Generic;

namespace Common.IdFactory
{
    [Startup(StartupType.Factory)]
    public class IdFactory<E, T> : Singleton<T>, IStartup where E : Enum where T : new()
    {
        protected readonly Dictionary<E, IdStorage> m_storages;
        public IdFactory()
        {
            m_storages = new Dictionary<E, IdStorage>();
        }
        public void Initialize()
        {
            
        }
        public int NextId(E storageType)
        {
            return m_storages[storageType].NextId();
        }
        public void LockId(E storageType, int id)
        {
            m_storages[storageType].LockId(id);
        }
        public void FreeId(E storageType, int id)
        {
            m_storages[storageType].FreeId(id);
        }
    }
}
