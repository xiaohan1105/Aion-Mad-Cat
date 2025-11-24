using System;
using System.Runtime.CompilerServices;

namespace Common.Database.Attributes
{
    [AttributeUsage(AttributeTargets.Property)]
    public class DbColumnAttribute : Attribute
    {
        public string Name { get; private set; }

        public DbColumnAttribute([CallerMemberName] string name = null)
        {
            Name = name;
        }
    }
}
