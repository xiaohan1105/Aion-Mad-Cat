using Common.Database.Enums;
using System;

namespace Common.Database.Attributes
{
    [AttributeUsage(AttributeTargets.Property)]
    public class DbForeignKeyAttribute : Attribute
    {
        public Type JoinTableType;
        public string ColumnName;
        public ForeignKeyType[] ForeignKeyTypes = null;
        public DbForeignKeyAttribute(Type type, string columnName, params ForeignKeyType[] types)
        {
            JoinTableType = type;
            ColumnName = columnName;
            ForeignKeyTypes = types;
        }
    }
}
