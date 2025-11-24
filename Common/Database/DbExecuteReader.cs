using Common.Database.Attributes;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Common.Database
{
    public class DbExecuteReader<T> : IDisposable where T : DbData
    {
        #region Variables
        protected MySqlDataReader m_reader;
        protected List<int> m_hashCodes;
        protected List<T> m_objects;
        protected List<string> m_selects;
        protected HashSet<JoinQueryProxy> m_joins;
        protected List<DbData> m_dbData;
        #endregion
        public DbExecuteReader(MySqlDataReader reader, List<string> selects, HashSet<JoinQueryProxy> joinsTypes)
        {
            m_reader = reader;
            m_hashCodes = new List<int>();
            m_objects = new List<T>();
            m_selects = selects != null ? selects : new List<string>();
            m_joins = joinsTypes != null ? joinsTypes : new HashSet<JoinQueryProxy>();
            ReadAllData();
        }
        #region Getters
        public int Count => m_objects.Count;
        public T GetObject()
        {
            return m_objects.FirstOrDefault();
        }
        public IEnumerable<T> GetObjects()
        {
            return m_objects;
        }
        #endregion
        protected void ReadAllData()
        {
            m_dbData = new List<DbData>();
            while (m_reader?.Read() ?? false)
            {
                ReadObject();
            }
            foreach (var join in m_joins)
            {
                var joinObjects = m_dbData.Where(d => d.GetType() == join.JoinType);
                foreach (var joinObject in joinObjects)
                {
                    foreach (var parent in m_dbData)
                    {
                        if (parent.GetType() == join.Type)
                        {
                            if (join.Property.GetValue(parent)?.Equals(join.JoinProperty.GetValue(joinObject)) ?? false)
                            {
                                parent.AddJoindData(joinObject);
                            }
                        }
                    }
                }
            }
            m_objects.AddRange(m_dbData.Where(d => d.GetType() == typeof(T)).Cast<T>());
        }
        protected void ReadObject()
        {
            var @object = GetDbObject(typeof(T));
            if (@object != null)
                m_dbData.Add(@object);
            DbData joinObject;
            foreach (var joinType in m_joins)
            {
                joinObject = GetDbObject(joinType.JoinType);
                if (joinObject != null)
                    m_dbData.Add(joinObject);
            }
        }
        protected DbData GetDbObject(Type type)
        {
            var keys = type.GetProperties().Where(p => p.IsDefined(typeof(DbPrimaryKeyAttribute), false));
            object value;
            HashCode hash = new HashCode();
            hash.Add(type.Name);
            foreach (var key in keys)
            {
                value = GetValue(type, key);
                hash.Add(value);
            }
            var hashCode = hash.ToHashCode();
            if (m_hashCodes.Contains(hashCode)) return null;
            m_hashCodes.Add(hashCode);

            bool isNullObj = true;
            var @object = (DbData)Activator.CreateInstance(type);
            foreach (var property in type.GetProperties())
            {
                value = GetValue(type, property);
                if (value == default) continue;
                if (value != null) isNullObj = false;
                property.SetValue(@object, value);
            }
            @object.PersistentState = PersistentState.Updated;
            @object.SetPropertiesState(PersistentState.Updated);
            return isNullObj ?  null : @object;
        }
        protected object GetValue(Type type, PropertyInfo property)
        {
            string name = null, collection = null, mainCollection = type.GetCustomAttribute<DbTableAttribute>()?.Name ?? type.Name;
            bool hasJoin = m_joins.Count > 0;

            if (property.SetMethod == null) return default;
            if (property.IsDefined(typeof(DbColumnAttribute), false))
            {
                name = property.GetCustomAttribute<DbColumnAttribute>().Name;
                collection = mainCollection;
            }
            if (property.IsDefined(typeof(DbJoinAttribute), false))
            {
                name = property.GetCustomAttribute<DbJoinAttribute>().ColumnName;
                var joinType = property.GetCustomAttribute<DbJoinAttribute>().JoinTableType;
                collection = joinType.GetCustomAttribute<DbTableAttribute>()?.Name ?? joinType.Name;
            }
            if (!m_selects.Contains("*") && !m_selects.Contains(hasJoin ? $"{collection}.{name} AS {collection}w{name}" : $"{collection}.{name}")) return default;
            if (name != null)
            {
                return GetValue(property.PropertyType, hasJoin ? $"{collection}w{name}" : name);
            }
            return default;
        }
        protected object GetValue(Type type, string name)
        {
            if (m_reader.IsDBNull(m_reader.GetOrdinal(name))) return null;
            switch (Type.GetTypeCode(type))
            {
                case TypeCode.Boolean:
                    return m_reader.GetBoolean(name);
                case TypeCode.Byte:
                    return m_reader.GetByte(name);
                case TypeCode.SByte:
                    return m_reader.GetSByte(name);
                case TypeCode.Char:
                    return m_reader.GetChar(name);
                case TypeCode.Int16:
                    return m_reader.GetInt16(name);
                case TypeCode.Int32:
                    return m_reader.GetInt32(name);
                case TypeCode.Int64:
                    return m_reader.GetInt64(name);
                case TypeCode.UInt16:
                    return m_reader.GetUInt16(name);
                case TypeCode.UInt32:
                    return m_reader.GetUInt32(name);
                case TypeCode.UInt64:
                    return m_reader.GetUInt64(name);
                case TypeCode.Single:
                    return m_reader.GetFloat(name);
                case TypeCode.Double:
                    return m_reader.GetDouble(name);
                case TypeCode.String:
                    return m_reader.GetString(name);
                case TypeCode.DateTime:
                    return m_reader.GetDateTime(name);
                case TypeCode.Object:
                    Type elementType = type.GetElementType();
                    if (elementType != null)
                    {
                        if (Type.GetTypeCode(elementType) == TypeCode.Byte)
                        {
                            return (byte[])m_reader[name];
                        }
                    }
                    if (Nullable.GetUnderlyingType(type) != null)
                    {
                        return GetValue(Nullable.GetUnderlyingType(type), name);
                    }
                    return "";
                default:
                    return null;
            }
        }
        public void Dispose()
        {
            m_objects.Clear();
            m_reader.Dispose();
        }
    }
}
