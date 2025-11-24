using Common.Models.Primitives;
using System;

namespace Common.IdFactory
{
    public class IdStorage
    {
        readonly object padlock = new object();
        readonly BitSet _idList;
        readonly int _minId;
        readonly int _maxId;
        readonly string _storageName;
        volatile int _nextMinId = 1;

        public IdStorage(int minId, int maxId, string storageName)
        {
            _minId = minId;
            _maxId = maxId;
            _storageName = storageName;
            _idList = new BitSet();
        }

        public int NextId()
        {
            lock (padlock)
            {
                int id = _nextMinId == int.MinValue ? int.MinValue : _idList.NextClearBit(_nextMinId);
                if (id + _minId == _maxId)
                {
                    throw new Exception("All id's are used, please clear your database");
                }
                _idList.Set(id);
                _nextMinId = id + 1;
                return _minId + id;
            }
        }
        public void LockIds(params int[] ids)
        {
            int n = ids.Length;
            int n2 = 0;
            while (n2 < n)
            {
                long value = ids[n2];
                int id = (int)(value - _minId);
                bool status = _idList.Get(id);
                if (status)
                {
                    throw new Exception("Storage:" + _storageName + " ID: " + id + " value: " + value + " is already taken, fatal error!!!");
                }
                _idList.Set(id);
                ++n2;
            }
            return;
        }
        public void LockId(int value)
        {
            int id = value - _minId;
            bool status = _idList.Get(id);
            if (status)
            {
                throw new Exception("Storage:" + _storageName + " ID: " + id + " value: " + value + " is already taken, fatal error!!!");
            }
            _idList.Set(id);
        }
        public void FreeId(int value)
        {
            int id = value - _minId;
            _idList.Set(id, false);
        }
    }
}
