using System;

namespace Common.Database.Attributes
{
    [AttributeUsage(AttributeTargets.Property)]
    public class DbIdLockAttribute : Attribute
    {
        public object IdLockEnum { get; private set; }
        public DbIdLockAttribute(object idLockEnum)
        {
            IdLockEnum = idLockEnum;
        }
    }
}
