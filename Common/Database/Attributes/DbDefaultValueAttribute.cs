using System;

namespace Common.Database.Attributes
{
    [AttributeUsage(AttributeTargets.Property)]
    public class DbDefaultValueAttribute : Attribute
    {
        public object Value { get; private set; }

        public DbDefaultValueAttribute(object value = null)
        {
            Value = value;
        }
    }
}
