using Common.IdFactory;
using Common.Startup;
using Common.Startup.Attributes;
using Common.Startup.Enums;
using Common.Utilities.Patterns;
using System;

namespace Common.Database
{
    [Startup(StartupType.Database)]
    public class DbCollection<E, idFactory, C> : Singleton<C>, IStartup where E : Enum where idFactory : new() where C : new()
    {
        public static bool GenerateDatabase()
        {
            return DbConnection.GenerateDatabase();
        }
        public void GenerateCollections()
        {
            try
            {
                DbConnection.InsertUpdate("SET FOREIGN_KEY_CHECKS = 0;");
                foreach (var property in GetType().GetProperties())
                {
                    if (property.PropertyType.GenericTypeArguments.Length == 0) continue;

                    property.PropertyType.GetMethod("GenerateDatabaseCollection").Invoke(property.GetValue(this), null);
                }
            }
            finally
            {
                DbConnection.InsertUpdate("SET FOREIGN_KEY_CHECKS = 1;");
            }
        }
        public void Initialize()
        {
            var idFactory = StartupService.Instance.GetStartup(typeof(IdFactory<E, idFactory>));
            foreach (var property in GetType().GetProperties())
            {
                if (property.PropertyType.GenericTypeArguments.Length > 1 && property.PropertyType.GenericTypeArguments[1] == typeof(E))
                {
                    property.PropertyType.GetMethod("Initialize").Invoke(property.GetValue(this), new object[] { idFactory });
                }
            }
        }
    }
}
