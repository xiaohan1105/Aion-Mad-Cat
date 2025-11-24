using Common.Database.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace Common.Database
{
    public class DbData : ICloneable
    {
        protected List<DbData> m_joinData;
        public ICollection<DbData> JoinData => m_joinData;
        public PersistentState PersistentState { get; set; }
        public Dictionary<string, PersistentState> PersistentStates { get; set; }
        protected DbData()
        {
            PersistentState = PersistentState.New;
            PersistentStates = new Dictionary<string, PersistentState>();
            m_joinData = new List<DbData>();
            foreach (var property in GetType().GetProperties())
            {
                if (property.IsDefined(typeof(DbColumnAttribute), false))
                {
                    PersistentStates.Add(property.Name, PersistentState.None);
                }
            }
        }
        protected void InitDefaults()
        {
            foreach (var property in GetType().GetProperties())
            {
                if (property.IsDefined(typeof(DbDefaultValueAttribute), false))
                {
                    property.SetValue(this, property.GetCustomAttribute<DbDefaultValueAttribute>().Value);
                }
            }
        }
        protected void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            if (PersistentState != PersistentState.New && PersistentState != PersistentState.None)
            {
                if (PersistentState != PersistentState.UpdateRequired && PersistentState != PersistentState.Deleted) PersistentState = PersistentState.UpdateRequired;
                PersistentStates[propertyName] = PersistentState.UpdateRequired;
            }
        }
        public void SetPropertiesState(PersistentState state)
        {
            List<string> keys = new List<string>(PersistentStates.Keys);
            foreach (var key in keys)
            {
                PersistentStates[key] = state;
            }
        }
        public void AddJoindData(DbData data)
        {
            if (!m_joinData.Contains(data))
                m_joinData.Add(data);
        }
        public void AddJoindDatas(IEnumerable<DbData> datas)
        {
            foreach (var data in datas)
            {
                AddJoindData(data);
            }
        }
        public TResult GetJoinData<TResult>() where TResult : DbData
        {
            return (TResult)m_joinData.FirstOrDefault(d => d.GetType().FullName == typeof(TResult).FullName);
        }        
        public IEnumerable<TResult> GetJoinDatas<TResult>() where TResult : DbData
        {
            return m_joinData.FindAll(d => d.GetType().FullName == typeof(TResult).FullName).Cast<TResult>();
        }
        public virtual TResult CastObject<TResult>()
        {
            return (TResult)Activator.CreateInstance(typeof(TResult), this);
        }

        public object Clone()
        {
            object clone = Activator.CreateInstance(GetType());

            foreach (var field in clone.GetType().GetRuntimeFields())
            {
                field.SetValue(clone, field.GetValue(this));
            }

            return clone;
        }

        public override bool Equals(object obj)
        {
            if (obj is DbData data)
            {
                if (GetType() != obj.GetType()) return false;
                foreach (var prop in data.GetType().GetProperties())//TODO Optimalization
                {
                    if (prop.IsDefined(typeof(DbPrimaryKeyAttribute), false))
                    {
                        if (!prop.GetValue(data)?.Equals(GetType().GetProperty(prop.Name).GetValue(this)) ?? false)
                            return false;
                    }
                }
            }
            return false;
        }

        public override int GetHashCode()
        {
            HashCode hash = new HashCode();
            hash.Add(GetType().Name);
            foreach (var prop in GetType().GetProperties())//TODO Optimalization
            {
                if (prop.IsDefined(typeof(DbPrimaryKeyAttribute), false))
                {
                    hash.Add(prop.GetValue(this));
                }
            }
            return hash.ToHashCode();
        }
        public override string ToString()
        {
            string result = $"{GetType().Name}: ";
            foreach (var prop in GetType().GetProperties())
            {
                if (prop.IsDefined(typeof(DbPrimaryKeyAttribute), false))
                {
                    result += $"{prop.Name}: {prop.GetValue(this)}, ";
                }
            }
            return result.Substring(0, result.Length - 2);
        }
    }
    public static class DbDataFunctions
    {
        public static IEnumerable<TResult> CastObjects<TResult>(this IEnumerable<DbData> objects)
        {
            List<TResult> results = new List<TResult>();
            foreach (var obj in objects)
            {
                results.Add(obj.CastObject<TResult>());
            }
            return results;
        }
    }
}
