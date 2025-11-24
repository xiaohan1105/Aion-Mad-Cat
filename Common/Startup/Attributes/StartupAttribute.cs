using Common.Startup.Enums;
using System;

namespace Common.Startup.Attributes
{
    [AttributeUsage(AttributeTargets.Class)]
    public class StartupAttribute : Attribute
    {
        public StartupType StartupType;

        public StartupAttribute(StartupType startupType)
        {
            StartupType = startupType;
        }
    }
}
