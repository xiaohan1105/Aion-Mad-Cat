using Common.Startup.Attributes;
using Common.Utilities.Patterns;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Common.Startup
{
    public class StartupService : Singleton<StartupService>
    {
        #region Variables
        protected List<IStartup> m_startups;
        #endregion
        public StartupService Initialize()
        {
            List<Type> types = new List<Type>();

            types.AddRange(Assembly.GetEntryAssembly().GetTypes().Where(t => !t.IsAbstract && t.IsClass && !t.IsGenericType && typeof(IStartup).IsAssignableFrom(t) && IsSubclassOfRawGeneric(typeof(Singleton<>), t) && t.IsDefined(typeof(StartupAttribute), true)));
            types.AddRange(Assembly.GetExecutingAssembly().GetTypes().Where(t => !t.IsAbstract && t.IsClass && !t.IsGenericType && typeof(IStartup).IsAssignableFrom(t) && IsSubclassOfRawGeneric(typeof(Singleton<>), t) && t.IsDefined(typeof(StartupAttribute), true)));

            m_startups = new List<IStartup>();

            foreach (var type in types)
            {
                m_startups.Add((IStartup)type.GetProperty("Instance", BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.FlattenHierarchy).GetGetMethod().Invoke(null, null));
            }

            m_startups.Sort((s1, s2) => s1.GetType().GetCustomAttribute<StartupAttribute>().StartupType.CompareTo(s2.GetType().GetCustomAttribute<StartupAttribute>().StartupType));
            return this;
        }
        public void Startup()
        {
            foreach (var startup in m_startups)
            {
                startup.Initialize();
            }
        }
        public IStartup GetStartup(Type type)
        {
            return m_startups.FirstOrDefault(s => s.GetType() == type || IsSubclassOfRawGeneric(type, s.GetType(), true));
        }
        static bool IsSubclassOfRawGeneric(Type generic, Type toCheck, bool name = false)
        {
            while (toCheck != null && toCheck != typeof(object))
            {
                var cur = name ? toCheck : toCheck.IsGenericType ? toCheck.GetGenericTypeDefinition() : toCheck;
                if ((name && generic.FullName == cur.FullName) || generic == cur)
                {
                    return true;
                }
                toCheck = toCheck.BaseType;
            }
            return false;
        }
    }
}
