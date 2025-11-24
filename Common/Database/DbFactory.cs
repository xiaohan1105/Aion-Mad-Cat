using Common.Config;
using Common.Startup;
using Common.Startup.Attributes;
using Common.Startup.Enums;
using Common.Utilities.Patterns;
using MySql.Data.MySqlClient;

namespace Common.Database
{
    [Startup(StartupType.Second)]
    public class DbFactory : Singleton<DbFactory>, IStartup
    {
        string connectionString, connectionNonDbString;
        public MySqlConnection Connection => new MySqlConnection(connectionString);
        public MySqlConnection ConnectionNonDb => new MySqlConnection(connectionNonDbString);

        public void Initialize()
        {
            MySqlConnectionStringBuilder builder = new MySqlConnectionStringBuilder();

            builder.Pooling = true;
            builder.Server = DatabaseConfig.Instance.DbHost;
            builder.Port = DatabaseConfig.Instance.DbPort;
            builder.UserID = DatabaseConfig.Instance.DbUserName;
            builder.Password = DatabaseConfig.Instance.DbPassword;

            connectionNonDbString = builder.ConnectionString;

            builder.Database = DatabaseConfig.Instance.DbName;

            connectionString = builder.ConnectionString;
        }
    }
}
