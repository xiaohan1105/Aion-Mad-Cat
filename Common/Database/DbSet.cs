using Common.Database.Attributes;
using Common.IdFactory;
using Common.Utilities;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Reflection;

namespace Common.Database
{
    public class DbSet<T, E, idFactory> : DbSet<T> where T : DbData where E : Enum where idFactory : IdFactory<E, idFactory>, new ()
    {
        public void Initialize(idFactory idFactory)
        {
            foreach (var propertie in typeof(T).GetProperties())
            {
                if (propertie.IsDefined(typeof(DbIdLockAttribute), false) && propertie.IsDefined(typeof(DbColumnAttribute), false))
                {
                    List<int> ids = new List<int>();
                    DbConnection.Select($"SELECT {propertie.GetCustomAttribute<DbColumnAttribute>().Name} FROM {m_collectionName}", (r) =>
                    {
                        while (r.Read()) ids.Add(r.GetInt32(propertie.GetCustomAttribute<DbColumnAttribute>().Name));
                    });
                    foreach (var id in ids)
                    {
                        idFactory.LockId((E)propertie.GetCustomAttribute<DbIdLockAttribute>().IdLockEnum, id);
                    }
                }
            }
        }
    }
    public class DbSet<T> where T : DbData
    {
        #region Variables
        protected readonly string m_collectionName;
        #endregion
        #region Properties
        public DbQuery<T> Query => new DbQuery<T>();
        #endregion
        public DbSet()
        {
            if (typeof(T).IsDefined(typeof(DbTableAttribute), false))
                m_collectionName = typeof(T).GetCustomAttribute<DbTableAttribute>().Name;
            else
                m_collectionName = typeof(T).Name;
        }
        public bool SaveObject(T @object)
        {
            if (@object == null) return false;
            if (@object.PersistentState == PersistentState.Updated) return true;

            byte attempt = 0;
            MySqlCommand mySqlCommand;
        StartQuery:
            if (attempt > 3) return false;
            mySqlCommand = DbQueryBuilder.BuildQuery(@object);
            if (mySqlCommand.Parameters.Count == 0) return true;
            MySqlErrorCode code = DbConnection.InsertUpdate(mySqlCommand);
            attempt++;
            switch (code)
            {
                case MySqlErrorCode.NoSuchTable:
                    GenerateDatabaseCollection();
                    goto StartQuery;
                case MySqlErrorCode.None:
                    @object.PersistentState = PersistentState.Updated;
                    @object.SetPropertiesState(PersistentState.Updated);
                    return true;
                default:
                    return false;
            }
        }
        public bool SaveObjects(IEnumerable<T> objects)
        {
            if (objects == null) return true;
            Dictionary<string, List<MySqlParameterCollection>> Delete = new Dictionary<string, List<MySqlParameterCollection>>();
            Dictionary<string, List<MySqlParameterCollection>> Insert = new Dictionary<string, List<MySqlParameterCollection>>();
            Dictionary<string, List<MySqlParameterCollection>> Update = new Dictionary<string, List<MySqlParameterCollection>>();
            byte attempt = 0;
            MySqlCommand mySqlCommand;
        StartQuery:
            if (attempt > 3) return false;
            foreach (var @object in objects)
            {
                if (@object == null) continue;
                var state = @object.PersistentState;
                switch (state)
                {
                    case PersistentState.New:
                        mySqlCommand = DbQueryBuilder.BuildQuery(@object);
                        if (mySqlCommand.Parameters.Count == 0) continue;
                        if (!Insert.ContainsKey(mySqlCommand.CommandText)) Insert.Add(mySqlCommand.CommandText, new List<MySqlParameterCollection>());
                        Insert[mySqlCommand.CommandText].Add(mySqlCommand.Parameters);
                        break;
                    case PersistentState.UpdateRequired:
                        mySqlCommand = DbQueryBuilder.BuildQuery(@object);
                        if (mySqlCommand.Parameters.Count == 0) continue;
                        if (!Update.ContainsKey(mySqlCommand.CommandText)) Update.Add(mySqlCommand.CommandText, new List<MySqlParameterCollection>());
                        Update[mySqlCommand.CommandText].Add(mySqlCommand.Parameters);
                        break;
                    case PersistentState.Deleted:
                        mySqlCommand = DbQueryBuilder.BuildQuery(@object);
                        if (mySqlCommand.Parameters.Count == 0) continue;
                        if (!Delete.ContainsKey(mySqlCommand.CommandText)) Delete.Add(mySqlCommand.CommandText, new List<MySqlParameterCollection>());
                        Delete[mySqlCommand.CommandText].Add(mySqlCommand.Parameters);
                        break;
                }
            }
            MySqlErrorCode code = MySqlErrorCode.None;
            if (Delete.Count > 0)
            {
                foreach (var groupQuery in Delete)
                {
                    code = DbConnection.InsertUpdates(groupQuery.Key, groupQuery.Value);
                }
            }
            if (Insert.Count > 0)
            {
                foreach (var groupQuery in Insert)
                {
                    code = DbConnection.InsertUpdates(groupQuery.Key, groupQuery.Value);
                }
            }
            if (Update.Count > 0)
            {
                foreach (var groupQuery in Update)
                {
                    code = DbConnection.InsertUpdates(groupQuery.Key, groupQuery.Value);
                }
            }
            attempt++;
            switch (code)
            {
                case MySqlErrorCode.NoSuchTable:
                    GenerateDatabaseCollection();
                    goto StartQuery;
                case MySqlErrorCode.None:
                    foreach (var @object in objects)
                    {
                        if (@object == null) continue;
                        @object.PersistentState = PersistentState.Updated;
                        @object.SetPropertiesState(PersistentState.Updated);
                    }
                    return true;
                default:
                    return false;
            }
        }
        public T GetObject()
        {
            return Query.Execute().GetObject();
        }
        public IEnumerable<T> GetObjects()
        {
            return Query.Execute().GetObjects();
        }
        public bool RemoveObject(T @object)
        {
            var oldState = @object.PersistentState;
            @object.PersistentState = PersistentState.Deleted;

            if (!SaveObject(@object))
            {
                @object.PersistentState = oldState;
                return false;
            }
            return true;
        }
        public bool RemoveObjects(IEnumerable<T> objects)
        {
            foreach (var @object in objects)
            {
                @object.PersistentState = PersistentState.Deleted;
            }
            return SaveObjects(objects);
        }
        public T Find(Expression<Func<T, object>> func, object value)
        {
            PropertyInfo prop = null;
            if (func.Body is MemberExpression)
                prop = (PropertyInfo)((MemberExpression)func.Body).Member;
            else
                prop = (PropertyInfo)((MemberExpression)((UnaryExpression)func.Body).Operand).Member;

            if (prop?.IsDefined(typeof(DbColumnAttribute)) ?? false)
            {
                return Query.Where(func).Equal(value).Execute().GetObject();
            }
            return default;
        }
        public IEnumerable<T> FindAll(Expression<Func<T, object>> func = null, object value = null)
        {
            if (func == null || value == null)
                return Query.Execute().GetObjects();

            PropertyInfo prop = null;
            if (func.Body is MemberExpression)
                prop = (PropertyInfo)((MemberExpression)func.Body).Member;
            else
                prop = (PropertyInfo)((MemberExpression)((UnaryExpression)func.Body).Operand).Member;

            if (prop?.IsDefined(typeof(DbColumnAttribute)) ?? false)
            {
                return Query.Where(func).Equal(value).Execute().GetObjects();
            }
            return new List<T>();
        }
        public bool GenerateDatabaseCollection()
        {
            string query = DbQueryBuilder.BuildCreateQuery<T>();
            Log.Info($"Create Database Collection: {m_collectionName}");
            return DbConnection.InsertUpdate(query) == MySqlErrorCode.None;
        }
    }
}
