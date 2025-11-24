using System;

namespace Common.Config
{
    [AttributeUsage(AttributeTargets.Property)]
    public class PropertieAttribute : Attribute
    {
        public string Name { get; private set; }
        public string Comment { get; private set; }

        public PropertieAttribute(string name, string comment = null)
        {
            Name = name;
            Comment = comment;
        }
    }
}
