using System;

namespace Common.Database.Attributes
{
    [AttributeUsage(AttributeTargets.Property)]
    public class DbTypeAttribute : Attribute
    {
        public string Type { get; private set; }

        public DbTypeAttribute(string type = null)
        {
            Type = type;
        }
    }
}
