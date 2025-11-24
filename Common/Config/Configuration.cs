using Common.Startup;
using Common.Startup.Attributes;
using Common.Startup.Enums;
using Common.Utilities;
using Common.Utilities.Patterns;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;

namespace Common.Config
{
    [Startup(StartupType.Config)]
    public class Configuration : Singleton<Configuration>, IStartup
    {
        public void Initialize()
        {
            List<Type> types = new List<Type>();

            types.AddRange(Assembly.GetEntryAssembly().GetTypes().Where(t => !t.IsAbstract && t.IsClass && !t.IsGenericType && typeof(IConfig).IsAssignableFrom(t)));
            types.AddRange(Assembly.GetExecutingAssembly().GetTypes().Where(t => !t.IsAbstract && t.IsClass && !t.IsGenericType && typeof(IConfig).IsAssignableFrom(t)));

            foreach (var type in types)
            {
                LoadConfigs((IConfig)type.GetProperty("Instance", BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.FlattenHierarchy).GetGetMethod().Invoke(null, null));
            }
        }
        public static void SaveConfigs(IConfig @object)
        {
            int count = 0;
            using (var writer = new StreamWriter(@object.FilePath))
            {
                foreach (var property in @object.GetType().GetProperties())
                {
                    if (property.IsDefined(typeof(PropertieAttribute), false))
                    {
                        writer.WriteLine($"#{property.GetCustomAttribute<PropertieAttribute>().Comment}");
                        writer.WriteLine($"{property.GetCustomAttribute<PropertieAttribute>().Name} = {property.GetValue(@object)}");
                        count++;
                    }
                }
            }
            Log.Info("-> Saved Config " + Path.GetFileName(@object.FilePath) + "\t\t" + count);
        }
        private static void LoadConfigs(IConfig @object)
        {
            var nameToVal = new Dictionary<string, string>();
            if (File.Exists(@object.FilePath))
            {
                string line;
                string[] parts;
                using (var reader = new StreamReader(@object.FilePath))
                {
                    while (!reader.EndOfStream)
                    {
                        line = reader.ReadLine();
                        if (line.StartsWith('#'))
                        {
                            continue;
                        }
                        parts = line.Split('=');
                        if (parts.Length < 2)
                        {
                            continue;
                        }
                        nameToVal.Add(parts[0].Trim(), parts[1].StartsWith(' ') ? parts[1].Substring(1) : parts[1]);
                    }
                }
                Log.Info("-> Loaded Config " + Path.GetFileName(@object.FilePath) + "\t\t" + nameToVal.Count);
                foreach (var property in @object.GetType().GetProperties())
                {
                    if (property.IsDefined(typeof(PropertieAttribute), false))
                    {
                        line = property.GetCustomAttribute<PropertieAttribute>().Name;
                        if (nameToVal.ContainsKey(line))
                        {
                            property.SetValue(@object, GetValue(property.PropertyType, nameToVal[line]));
                        }
                    }
                }
            }
        }
        private static object GetValue(Type type, string strValue)
        {
            switch (Type.GetTypeCode(type))
            {
                case TypeCode.Boolean:
                    return bool.Parse(strValue);
                case TypeCode.Byte:
                    return byte.Parse(strValue);
                case TypeCode.SByte:
                    return sbyte.Parse(strValue);
                case TypeCode.Char:
                    return char.Parse(strValue);
                case TypeCode.Int16:
                    return short.Parse(strValue);
                case TypeCode.Int32:
                    return int.Parse(strValue);
                case TypeCode.Int64:
                    return long.Parse(strValue);
                case TypeCode.UInt16:
                    return ushort.Parse(strValue);
                case TypeCode.UInt32:
                    return uint.Parse(strValue);
                case TypeCode.UInt64:
                    return ulong.Parse(strValue); ;
                case TypeCode.Single:
                    return float.Parse(strValue);
                case TypeCode.Double:
                    return double.Parse(strValue);
                case TypeCode.String:
                    return strValue;
                case TypeCode.DateTime:
                    return DateTime.Parse(strValue);
                default:
                    return null;
            }
        }
    }
}
