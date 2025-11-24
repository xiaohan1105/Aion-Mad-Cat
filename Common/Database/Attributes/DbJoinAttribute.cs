using Common.Database.Enums;
using System;

namespace Common.Database.Attributes
{
    [AttributeUsage(AttributeTargets.Property)]
    public class DbJoinAttribute : Attribute
    {
        public Type FromTableType;
        public Type JoinTableType;
        public string ColumnName;
        public string FromName;
        public string JoinName;
        public JoinType Type;
        public DbJoinAttribute(Type joinTableType, string refColumnName, string fromColumnName = "", string joinColumnName = "", JoinType type = JoinType.Inner)
        {
            FromTableType = null;
            JoinTableType = joinTableType;
            ColumnName = refColumnName;
            FromName = fromColumnName;
            JoinName = joinColumnName;
            Type = type;
        }
        public DbJoinAttribute(Type fromTableType, Type joinTableType, string refColumnName, string fromColumnName = "", string joinColumnName = "", JoinType type = JoinType.Inner)
        {
            FromTableType = fromTableType;
            JoinTableType = joinTableType;
            ColumnName = refColumnName;
            FromName = fromColumnName;
            JoinName = joinColumnName;
            Type = type;
        }
    }
}
