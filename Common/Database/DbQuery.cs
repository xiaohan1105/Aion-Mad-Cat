using Common.Database.Attributes;
using Common.Database.Enums;
using Common.Utilities;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Reflection;

namespace Common.Database
{
    public class DbQuery<T> where T : DbData
    {
        #region Variables
        string m_collectionName;
        bool m_delete;
        List<string> m_selects;
        HashSet<JoinQueryProxy> m_joinQueries;
        List<WhereQuery> m_wheres;
        List<bool> m_wheresRelations;
        MySqlCommand m_command;
        #endregion
        #region Properties
        internal string CollectionName => m_collectionName;
        #endregion
        public DbQuery()
        {
            m_collectionName = typeof(T).GetCustomAttribute<DbTableAttribute>().Name;
            m_delete = false;
            m_selects = new List<string>();
            m_joinQueries = new HashSet<JoinQueryProxy>();
            m_wheres = new List<WhereQuery>();
            m_wheresRelations = new List<bool>();
            m_command = new MySqlCommand();
        }
        public DbQuery<T> Select<TResult>(Expression<Func<T, TResult>> func)
        {
            if (!m_selects.Contains("*"))
            {
                var prop = (PropertyInfo)((MemberExpression)func.Body).Member;
                if (prop.IsDefined(typeof(DbJoinAttribute)))
                {
                    var type = prop.GetCustomAttribute<DbJoinAttribute>().FromTableType;
                    m_selects.Add($"{(type.IsDefined(typeof(DbTableAttribute), false) ? type.GetCustomAttribute<DbTableAttribute>().Name : type.Name)}.{prop.GetCustomAttribute<DbJoinAttribute>().FromName}");
                }
                else
                {
                    m_selects.Add($"{m_collectionName}.{prop.GetCustomAttribute<DbColumnAttribute>().Name}");
                }
            }
            return this;
        }
        public DbQuery<T> Delete()
        {
            m_delete = true;
            return this;  
        }
        #region Joins
        private void AddJoinQuery(JoinQueryProxy joinQuery)
        {
            m_joinQueries.Add(joinQuery);
        }
        /// <summary>
        /// Just for One to One relationships
        /// Possible One to Many but just low count
        /// </summary>
        /// <typeparam name="TJoin"></typeparam>
        /// <param name="func"></param>
        /// <returns></returns>
        public JoinQuery<TJoin> Join<TJoin>(Expression<Func<T, object>> func) where TJoin : DbData => new JoinQuery<TJoin>(this, func);
        #endregion
        #region Wheres
        public WhereQuery Where(Expression<Func<T, object>> func)
        {
            PropertyInfo prop = null;
            if (func.Body is MemberExpression)
                prop = (PropertyInfo)((MemberExpression)func.Body).Member;
            else
                prop = (PropertyInfo)((MemberExpression)((UnaryExpression)func.Body).Operand).Member;

            if (prop?.IsDefined(typeof(DbJoinAttribute)) ?? false)
            {
                var type = prop.GetCustomAttribute<DbJoinAttribute>().FromTableType;
                return new WhereQuery(this, $"{(type.IsDefined(typeof(DbTableAttribute), false) ? type.GetCustomAttribute<DbTableAttribute>().Name : type.Name)}.{prop.GetCustomAttribute<DbJoinAttribute>().FromName}");
            }
            else
            {
                return new WhereQuery(this, $"{m_collectionName}.{prop.GetCustomAttribute<DbColumnAttribute>().Name}");
            }
        }
        public DbQuery<T> And()
        {
            m_wheresRelations.Add(true);
            return this;
        }
        public DbQuery<T> Or()
        {
            m_wheresRelations.Add(false);
            return this;
        }
        internal void AddWhere(WhereQuery query)
        {
            m_wheres.Add(query);
        }
        #endregion
        protected void BuildQuery()
        {
            string query = m_delete ? "DELETE " : "SELECT ";
            var type = typeof(T);
            if (Array.Exists(type.GetProperties(), p => p.IsDefined(typeof(DbJoinAttribute), false)))
            {
                var props = Array.FindAll(type.GetProperties(), p => p.IsDefined(typeof(DbJoinAttribute), false));
                foreach (var prop in props)
                {
                    PropertyInfo property;
                    var join = prop.GetCustomAttribute<DbJoinAttribute>();
                    string fromTable;
                    string joinTable = join.JoinTableType.IsDefined(typeof(DbTableAttribute), false) ? join.JoinTableType.GetCustomAttribute<DbTableAttribute>().Name : join.JoinTableType.Name;
                    string fromName = join.FromName, joinName = join.JoinName;
                    PropertyInfo foreign = null;
                    var joinType = type;
                    if (join.FromTableType == null)
                    {
                        fromTable = m_collectionName;
                        property = Array.Find(type.GetProperties(), p => p.IsDefined(typeof(DbForeignKeyAttribute), false) && p.GetCustomAttribute<DbForeignKeyAttribute>().JoinTableType == join.JoinTableType);
                        if (property == null) continue;
                        fromName = property.GetCustomAttribute<DbColumnAttribute>().Name;
                        joinName = property.GetCustomAttribute<DbForeignKeyAttribute>().ColumnName;
                        foreign = Array.Find(join.JoinTableType.GetProperties(), p => p.IsDefined(typeof(DbColumnAttribute), false) && p.GetCustomAttribute<DbColumnAttribute>().Name == joinName);
                    }
                    else
                    {
                        fromTable = join.FromTableType.IsDefined(typeof(DbTableAttribute), false) ? join.FromTableType.GetCustomAttribute<DbTableAttribute>().Name : join.FromTableType.Name;

                        if (fromName == string.Empty)
                        {
                            if (foreign == null)
                            {
                                foreign = Array.Find(join.FromTableType.GetProperties(), p => p.IsDefined(typeof(DbForeignKeyAttribute), false) && p.GetCustomAttribute<DbForeignKeyAttribute>().JoinTableType == join.JoinTableType);
                                if (foreign == null) continue;
                            }
                            fromName = foreign.GetCustomAttribute<DbColumnAttribute>().Name;
                            property = foreign;
                        }
                        else
                        {
                            property = Array.Find(join.FromTableType.GetProperties(), p => p.IsDefined(typeof(DbColumnAttribute), false) && p.GetCustomAttribute<DbColumnAttribute>().Name == join.FromName);
                            if (property == null) continue;
                        }
                        if (joinName == string.Empty)
                        {
                            if (foreign == null)
                            {
                                foreign = Array.Find(join.JoinTableType.GetProperties(), p => p.IsDefined(typeof(DbForeignKeyAttribute), false) && p.GetCustomAttribute<DbForeignKeyAttribute>().JoinTableType == join.FromTableType);
                                if (foreign == null) continue;
                            }
                            joinName = foreign.GetCustomAttribute<DbForeignKeyAttribute>().ColumnName;
                        }
                        else
                        {
                            foreign = Array.Find(join.JoinTableType.GetProperties(), p => p.IsDefined(typeof(DbColumnAttribute), false) && p.GetCustomAttribute<DbColumnAttribute>().Name == join.JoinName);
                            if (foreign == null) continue;
                        }
                        joinType = join.FromTableType;
                    }
                    m_joinQueries.Add(new JoinQueryProxy(joinType, join.JoinTableType, property, foreign, $"{join.Type} JOIN {joinTable} ON {fromTable}.{fromName}={joinTable}.{joinName}"));
                }
            }
            if (m_joinQueries.Count > 0)
            {
                for (int i = 0; i < m_selects.Count; i++)
                {
                    m_selects[i] = $"{m_selects[i]} AS {m_selects[i].Replace(".", "w")}";
                }
                string collection;
                foreach (var joinQuery in m_joinQueries)
                {
                    collection = joinQuery.JoinType.IsDefined(typeof(DbTableAttribute), false) ? joinQuery.JoinType.GetCustomAttribute<DbTableAttribute>().Name : joinQuery.JoinType.Name;
                    foreach (var prop in joinQuery.JoinType.GetProperties())
                    {
                        if (prop.IsDefined(typeof(DbColumnAttribute), false))
                            m_selects.Add($"{collection}.{prop.GetCustomAttribute<DbColumnAttribute>().Name} AS {collection}w{prop.GetCustomAttribute<DbColumnAttribute>().Name}");
                    }
                }
                collection = type.IsDefined(typeof(DbTableAttribute), false) ? type.GetCustomAttribute<DbTableAttribute>().Name : type.Name;
                foreach (var prop in type.GetProperties())
                {
                    if (prop.IsDefined(typeof(DbColumnAttribute), false))
                        m_selects.Add($"{collection}.{prop.GetCustomAttribute<DbColumnAttribute>().Name} AS {collection}w{prop.GetCustomAttribute<DbColumnAttribute>().Name}");
                }
            }
            if (m_selects.Count == 0 && m_joinQueries.Count == 0) m_selects.Add("*");
            foreach (var select in m_selects)
            {
                query += $"{select}, ";
            }
            query = query.Substring(0, query.Length - 2);
            query += $" FROM {m_collectionName} ";
            if (m_joinQueries.Count > 0)
            {
                foreach (var join in m_joinQueries)
                {
                    query += $"{join.Query} ";
                }
            }
            if (m_wheres.Count > 0)
            {
                query += $" WHERE ";
                for (int i = 0; i < m_wheres.Count; i++)
                {
                    query += m_wheres[i].ToString();
                    if (m_wheresRelations.Count > i)
                    {
                        query += $" {(m_wheresRelations[i] ? "AND" : "OR")} ";
                    }
                    m_wheres[i].AddParams(m_command);
                }
            }
            m_command.CommandText = query;
        }
        public DbExecuteReader<T> Execute()
        {
            DbExecuteReader<T> reader = new DbExecuteReader<T>(null, m_selects, m_joinQueries);
            try
            {
                BuildQuery();
                DbConnection.Select(m_command, r => reader = new DbExecuteReader<T>(r, m_selects, m_joinQueries));
            }
            catch (Exception e)
            {
                Log.Error(e);
            }
            return reader;
        }
        public class JoinQuery<TJoin> where TJoin : DbData
        {
            #region Variables
            protected DbQuery<T> m_mainQuery;

            protected PropertyInfo m_property;

            protected string m_colletion;
            protected string m_column;
            #endregion
            public JoinQuery(DbQuery<T> mainQuery, Expression<Func<T, object>> func)
            {
                m_mainQuery = mainQuery;
                m_colletion = mainQuery.CollectionName;
                m_property = GetProperty(func);
                m_column = GetColumnName(m_property);
            }
            public DbQuery<T> InnerJoin(Expression<Func<TJoin, object>> func)
            {
                return Join(func, JoinType.Inner);
            }
            public DbQuery<T> LeftJoin(Expression<Func<TJoin, object>> func)
            {
                return Join(func, JoinType.Left);
            }
            public DbQuery<T> RightJoin(Expression<Func<TJoin, object>> func)
            {
                return Join(func, JoinType.Right);
            }
            public DbQuery<T> FullJoin(Expression<Func<TJoin, object>> func)
            {
                return Join(func, JoinType.Full);
            }
            protected DbQuery<T> Join(Expression<Func<TJoin, object>> func, JoinType joinType)
            {
                var joinProperty = GetProperty(func);
                m_mainQuery.AddJoinQuery(new JoinQueryProxy(typeof(T), typeof(TJoin), m_property, joinProperty, $"{joinType} JOIN {GetCollectionName(joinProperty)} ON {m_colletion}.{m_column}={GetCollectionName(joinProperty)}.{GetColumnName(joinProperty)}"));
                return m_mainQuery;
            }
            static string GetCollectionName(PropertyInfo prop)
            {
                return prop == null ? string.Empty : prop.DeclaringType.IsDefined(typeof(DbTableAttribute), false) ? prop.DeclaringType.GetCustomAttribute<DbTableAttribute>().Name : prop.DeclaringType.Name;
            }
            static string GetColumnName(PropertyInfo prop)
            {
                return prop == null ? string.Empty : prop.GetCustomAttribute<DbColumnAttribute>().Name;
            }
            static PropertyInfo GetProperty<TResult>(Expression<Func<TResult, object>> func)
            {
                PropertyInfo prop = null;
                if (func.Body is MemberExpression)
                    prop = (PropertyInfo)((MemberExpression)func.Body).Member;
                else
                    prop = (PropertyInfo)((MemberExpression)((UnaryExpression)func.Body).Operand).Member;
                return prop;
            }
        }
        public class WhereQuery
        {
            #region Variables
            protected string m_columnName;
            protected WhereQueryType m_type;
            protected List<object> m_values;
            protected DbQuery<T> m_parent;
            #endregion
            public WhereQuery(DbQuery<T> parent, string columnName)
            {
                m_parent = parent;
                m_columnName = columnName;
                m_type = WhereQueryType.Equal;
                m_values = new List<object>();
            }

            #region Relations
            public DbQuery<T> Equal(object @object)
            {
                m_type = WhereQueryType.Equal;
                m_values.Add(@object);
                m_parent.AddWhere(this);
                return m_parent;
            }
            public DbQuery<T> GreaterThan(object @object)
            {
                m_type = WhereQueryType.GreaterThan;
                m_values.Add(@object);
                m_parent.AddWhere(this);
                return m_parent;
            }
            public DbQuery<T> LessThan(object @object)
            {
                m_type = WhereQueryType.LessThan;
                m_values.Add(@object);
                m_parent.AddWhere(this);
                return m_parent;
            }
            public DbQuery<T> GreaterThanOrEqual(object @object)
            {
                m_type = WhereQueryType.GreaterThanOrEqual;
                m_values.Add(@object);
                m_parent.AddWhere(this);
                return m_parent;
            }
            public DbQuery<T> LessThanOrEqual(object @object)
            {
                m_type = WhereQueryType.LessThanOrEqual;
                m_values.Add(@object);
                m_parent.AddWhere(this);
                return m_parent;
            }
            public DbQuery<T> NotEqual(object @object)
            {
                m_type = WhereQueryType.NotEqual;
                m_values.Add(@object);
                m_parent.AddWhere(this);
                return m_parent;
            }
            public DbQuery<T> Between(object @object1, object @object2)
            {
                m_type = WhereQueryType.Between;
                m_values.Add(@object1);
                m_values.Add(@object2);
                m_parent.AddWhere(this);
                return m_parent;
            }
            public DbQuery<T> Like(object @object)
            {
                m_type = WhereQueryType.Like;
                m_values.Add(@object);
                m_parent.AddWhere(this);
                return m_parent;
            }
            public DbQuery<T> In(params object[] objects)
            {
                m_type = WhereQueryType.Like;
                m_values.AddRange(objects);
                m_parent.AddWhere(this);
                return m_parent;
            }
            #endregion
            public void AddParams(MySqlCommand command)
            {
                switch (m_type)
                {
                    case WhereQueryType.Equal:
                    case WhereQueryType.GreaterThan:
                    case WhereQueryType.LessThan:
                    case WhereQueryType.GreaterThanOrEqual:
                    case WhereQueryType.LessThanOrEqual:
                    case WhereQueryType.NotEqual:
                    case WhereQueryType.Like:
                        command.Parameters.AddWithValue($"@{m_columnName}", m_values[0]);
                        break;
                    case WhereQueryType.Between:
                    case WhereQueryType.In:
                        for (int i = 0; i < m_values.Count; i++)
                        {
                            command.Parameters.AddWithValue($"@{m_columnName}{i}", m_values[i]);
                        }
                        break;
                    default:
                        break;
                }
            }
            public override string ToString()
            {
                switch (m_type)
                {
                    case WhereQueryType.Equal:
                        return $"{m_columnName} = @{m_columnName}";
                    case WhereQueryType.GreaterThan:
                        return $"{m_columnName} > @{m_columnName}";
                    case WhereQueryType.LessThan:
                        return $"{m_columnName} < @{m_columnName}";
                    case WhereQueryType.GreaterThanOrEqual:
                        return $"{m_columnName} >= @{m_columnName}";
                    case WhereQueryType.LessThanOrEqual:
                        return $"{m_columnName} <= @{m_columnName}";
                    case WhereQueryType.NotEqual:
                        return $"{m_columnName} != @{m_columnName}";
                    case WhereQueryType.Between:
                        return $"{m_columnName} BETWEEN @{m_columnName}0 AND @{m_columnName}1";
                    case WhereQueryType.Like:
                        return $"{m_columnName} LIKE @{m_columnName}";
                    case WhereQueryType.In:
                        string result = $"{m_columnName} IN (";
                        int i = 0;
                        foreach (var value in m_values)
                        {
                            result += $"'@{m_columnName}{i++}',";
                        }
                        return result.Substring(0, result.Length - 1) + ")";
                    default:
                        return base.ToString();
                }
            }
        }
        public enum WhereQueryType
        {
            Equal,
            GreaterThan,
            LessThan,
            GreaterThanOrEqual,
            LessThanOrEqual,
            NotEqual,
            Between,
            Like,
            In
        }
    }
    public class JoinQueryProxy
    {
        #region Variables
        protected Type m_type;
        protected Type m_joinType;
        protected PropertyInfo m_property;
        protected PropertyInfo m_joinProperty;
        protected string m_query;
        #endregion
        #region Properties
        public Type Type => m_type;
        public Type JoinType => m_joinType;
        public PropertyInfo Property => m_property;
        public PropertyInfo JoinProperty => m_joinProperty;
        public string Query => m_query;
        #endregion

        public JoinQueryProxy(Type type, Type joinType, PropertyInfo property, PropertyInfo joinProperty, string query)
        {
            m_type = type;
            m_joinType = joinType;
            m_property = property;
            m_joinProperty = joinProperty;
            m_query = query;
        }

        public override string ToString()
        {
            return $"{m_type.Name}.{m_property.Name} = {m_joinType.Name}.{m_joinProperty.Name}";
        }

        public override bool Equals(object obj)
        {
            return obj is JoinQueryProxy proxy &&
                   m_query.Equals(proxy.m_query, StringComparison.OrdinalIgnoreCase);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(m_query);
        }
    }
}
