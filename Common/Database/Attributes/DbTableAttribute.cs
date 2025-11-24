using System;
using System.Runtime.CompilerServices;

namespace Common.Database.Attributes
{
    [AttributeUsage(AttributeTargets.Class)]
    public class DbTableAttribute : Attribute
    {
        public string Name { get; private set; }

        public DbTableAttribute([CallerMemberName] string name = null)
        {
            Name = name.ToLower().Trim();
        }
    }
}
