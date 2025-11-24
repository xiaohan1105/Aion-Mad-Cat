using System;

namespace Common.Database.Attributes
{
    [AttributeUsage(AttributeTargets.Property)]
    public class DbPrimaryKeyAttribute : Attribute
    {
        public bool AutoIncrement { get; set; }
        public DbPrimaryKeyAttribute(bool autoIncrement = false)
        {
            AutoIncrement = autoIncrement;
        }
    }
}
