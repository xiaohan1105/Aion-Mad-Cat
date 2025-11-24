using Common.Database.Attributes;
using Common.Database.Enums;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Reflection;

namespace Common.Database
{
    class DbQueryBuilder
    {
        public static MySqlCommand BuildQuery(DbData @object)
        {
            switch (@object.PersistentState)
            {
                case PersistentState.New:
                    return GetInsertQuery(@object);
                case PersistentState.Deleted:
                    return GetDeleteQuery(@object);
                case PersistentState.UpdateRequired:
                    return GetUpdateQuery(@object);
                default:
                    return null;
            }
        }
        public static string BuildCreateQuery<T>() where T : DbData
        {
            List<string> primaryKeys = new List<string>();
            List<PropertyInfo> foreignPropertyKeys = new List<PropertyInfo>();
            var type = typeof(T);
            string collectionName = type.GetCustomAttribute<DbTableAttribute>().Name;
            string query = $"DROP TABLE IF EXISTS `{collectionName}`; CREATE TABLE `{collectionName}` (", name;
            object defaultValue;
            foreach (var property in type.GetProperties())
            {
                if (property.IsDefined(typeof(DbColumnAttribute), false))
                {
                    name = property.GetCustomAttribute<DbColumnAttribute>().Name;
                    if (property.IsDefined(typeof(DbTypeAttribute), false))
                    {
                        query += $"`{name}` {property.GetCustomAttribute<DbTypeAttribute>().Type} ";
                    }
                    else
                    {
                        query += $"`{name}` {GetColumnType(property.PropertyType)} ";
                    }
                    if (property.IsDefined(typeof(DbDefaultValueAttribute), false))
                    {
                        defaultValue = property.GetCustomAttribute<DbDefaultValueAttribute>().Value;
                        query += $"DEFAULT {(defaultValue == null ? "NULL" : $"{defaultValue}")}";
                    }
                    else if (Nullable.GetUnderlyingType(property.PropertyType) != null)
                    {
                        query += $"DEFAULT NULL";
                    }
                    else
                    {
                        query += "NOT NULL";
                    }
                    if (property.IsDefined(typeof(DbPrimaryKeyAttribute), false))
                    {
                        primaryKeys.Add(name);
                        if (property.GetCustomAttribute<DbPrimaryKeyAttribute>().AutoIncrement)
                        {
                            query += " AUTO_INCREMENT, ";
                        }
                        else
                        {
                            query += ", ";
                        }
                    }
                    if (property.IsDefined(typeof(DbForeignKeyAttribute), false))
                    {
                        foreignPropertyKeys.Add(property);
                    }
                    if (!query.EndsWith(", "))
                        query += ", ";
                }
            }
            if (primaryKeys.Count > 0)
            {
                query += "PRIMARY KEY (";
                foreach (var keyName in primaryKeys)
                {
                    query += $"`{keyName}`, ";
                }
                query = query.Substring(0, query.Length - 2) + "), ";
            }
            int i = 1;
            if (foreignPropertyKeys.Count > 0)
            {
                DbForeignKeyAttribute tmp;
                string refTableName;
                foreach (var property in foreignPropertyKeys)
                {
                    tmp = property.GetCustomAttribute<DbForeignKeyAttribute>();
                    refTableName = tmp.JoinTableType.IsDefined(typeof(DbTableAttribute), false) ? tmp.JoinTableType.GetCustomAttribute<DbTableAttribute>().Name : tmp.JoinTableType.Name;
                    query += $"CONSTRAINT `{collectionName}_ibfk_{i++}` FOREIGN KEY (`{property.GetCustomAttribute<DbColumnAttribute>().Name}`) REFERENCES `{refTableName}` (`{tmp.ColumnName}`) ";
                    if (tmp.ForeignKeyTypes != null)
                    {
                        foreach (var keyType in tmp.ForeignKeyTypes)
                        {
                            query += keyType.GetSqlName() + " ";
                        }
                    }
                    query += ", ";
                }
            }
            return query.Substring(0, query.Length - 2) + ") ENGINE=InnoDB DEFAULT CHARSET=utf8;";
        }
        static string GetColumnType(Type type)
        {
            switch (Type.GetTypeCode(type))
            {
                case TypeCode.Boolean:
                    return "boolean";
                case TypeCode.Byte:
                    return "tinyint unsigned";
                case TypeCode.SByte:
                    return "tinyint";
                case TypeCode.Char:
                    return "char(36)";
                case TypeCode.Int16:
                    return "smallint";
                case TypeCode.Int32:
                    return "int";
                case TypeCode.Int64:
                    return "bigint";
                case TypeCode.UInt16:
                    return "smallint unsigned";
                case TypeCode.UInt32:
                    return "int unsigned";
                case TypeCode.UInt64:
                    return "bigint unsigned";
                case TypeCode.Single:
                    return "float";
                case TypeCode.Double:
                    return "double";
                case TypeCode.String:
                    return "varchar(255)";
                case TypeCode.DateTime:
                    return "datetime";
                case TypeCode.Object:
                    Type elementType = type.GetElementType();
                    if (elementType != null)
                    {
                        if (Type.GetTypeCode(elementType) == TypeCode.Byte)
                        {
                            return "blob";
                        }
                    }
                    if (Nullable.GetUnderlyingType(type) != null)
                    {
                        return GetColumnType(Nullable.GetUnderlyingType(type));
                    }
                    return "";
                default:
                    return "";
            }
        }
        static MySqlDbType GetMySqlDbType(Type type)
        {
            switch (Type.GetTypeCode(type))
            {
                case TypeCode.Boolean:
                    return MySqlDbType.Bit;
                case TypeCode.Byte:
                    return MySqlDbType.UByte;
                case TypeCode.SByte:
                    return MySqlDbType.Byte;
                case TypeCode.Char:
                    return MySqlDbType.TinyText;
                case TypeCode.Int16:
                    return MySqlDbType.Int16;
                case TypeCode.Int32:
                    return MySqlDbType.Int32;
                case TypeCode.Int64:
                    return MySqlDbType.Int64;
                case TypeCode.UInt16:
                    return MySqlDbType.UInt16;
                case TypeCode.UInt32:
                    return MySqlDbType.UInt32;
                case TypeCode.UInt64:
                    return MySqlDbType.UInt64;
                case TypeCode.Single:
                    return MySqlDbType.Float;
                case TypeCode.Double:
                    return MySqlDbType.Double;
                case TypeCode.String:
                    return MySqlDbType.VarString;
                case TypeCode.DateTime:
                    return MySqlDbType.DateTime;
                case TypeCode.Object:
                    Type elementType = type.GetElementType();
                    if (elementType != null)
                    {
                        if (Type.GetTypeCode(elementType) == TypeCode.Byte)
                        {
                            return MySqlDbType.Blob;
                        }
                    }
                    if (Nullable.GetUnderlyingType(type) != null)
                    {
                        return GetMySqlDbType(Nullable.GetUnderlyingType(type));
                    }
                    return MySqlDbType.VarString;
                default:
                    return MySqlDbType.VarString;
            }
        }
        static MySqlCommand GetInsertQuery(DbData @object)
        {
            MySqlCommand command = new MySqlCommand();
            var type = @object.GetType();
            string collectionName = type.GetCustomAttribute<DbTableAttribute>().Name;
            string query = $"INSERT INTO `{collectionName}` (", name;
            MySqlParameter param;
            foreach (var property in type.GetProperties())
            {
                if (property.IsDefined(typeof(DbColumnAttribute), false))
                {
                    name = property.GetCustomAttribute<DbColumnAttribute>().Name;
                    query += $"`{name}`, ";
                    command.Parameters.Add(param = new MySqlParameter($"@{property.Name}", GetMySqlDbType(property.PropertyType)));
                    param.Value = property.GetValue(@object);
                }
            }
            query = query.Substring(0, query.Length - 2) + ")";
            query += " VALUES (";
            foreach (MySqlParameter parameter in command.Parameters)
            {
                query += $"{parameter.ParameterName}, ";
            }
            command.CommandText = query.Substring(0, query.Length - 2) + ")";
            return command;
        }
        static MySqlCommand GetDeleteQuery(DbData @object)
        {
            MySqlCommand command = new MySqlCommand();
            var type = @object.GetType();
            string collectionName = type.GetCustomAttribute<DbTableAttribute>().Name;
            string query = $"DELETE FROM `{collectionName}` WHERE ", name;
            MySqlParameter param;
            foreach (var property in type.GetProperties())
            {
                if (property.IsDefined(typeof(DbColumnAttribute), false))
                {
                    name = property.GetCustomAttribute<DbColumnAttribute>().Name;
                    if (property.IsDefined(typeof(DbPrimaryKeyAttribute), false))
                    {
                        query += $"`{name}` = @{property.Name} AND ";
                        command.Parameters.Add(param = new MySqlParameter($"@{property.Name}", GetMySqlDbType(property.PropertyType)));
                        param.Value = property.GetValue(@object);
                    }
                }
            }
            command.CommandText = query.Substring(0, query.Length - 5);
            return command;
        }
        static MySqlCommand GetUpdateQuery(DbData @object)
        {
            MySqlCommand command = new MySqlCommand();
            var type = @object.GetType();
            string collectionName = type.GetCustomAttribute<DbTableAttribute>().Name;
            string query = $"UPDATE `{collectionName}` SET ", name;
            var whereNamesLocal = new List<string>();
            var whereParNamesLocal = new List<string>();
            PersistentState state;
            MySqlParameter param;
            foreach (var property in type.GetProperties())
            {
                if (property.IsDefined(typeof(DbColumnAttribute), false))
                {
                    name = property.GetCustomAttribute<DbColumnAttribute>().Name;
                    if (!property.IsDefined(typeof(DbPrimaryKeyAttribute), false))
                    {
                        state = @object.PersistentStates[property.Name];
                        if (state == PersistentState.UpdateRequired)
                        {
                            query += $"`{name}` = @{property.Name}, ";
                            command.Parameters.Add(param = new MySqlParameter($"@{property.Name}", GetMySqlDbType(property.PropertyType)));
                            param.Value = property.GetValue(@object);
                        }
                    }
                    else
                    {
                        whereNamesLocal.Add($"{name}");
                        whereParNamesLocal.Add($"@{property.Name}");
                        command.Parameters.Add(param = new MySqlParameter($"@{property.Name}", GetMySqlDbType(property.PropertyType)));
                        param.Value = property.GetValue(@object);
                    }
                }
            }
            query = query.Substring(0, query.Length - 2) + (whereNamesLocal.Count > 0 ? " WHERE " : "");
            for (int i = 0; i < whereNamesLocal.Count; i++)
            {
                query += $"`{whereNamesLocal[i]}` = {whereParNamesLocal[i]} AND ";
            }
            command.CommandText = query.Substring(0, query.Length - (whereNamesLocal.Count > 0 ? 5 : 2));
            return command;
        }
    }
}
