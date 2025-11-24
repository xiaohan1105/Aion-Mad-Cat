using Common.Utilities.Patterns;

namespace Common.Config
{
    public class DatabaseConfig : AConfig<DatabaseConfig>
    {
        public override string FilePath => ".\\config\\database.properties";
        #region Properties
        [Propertie("network.db.host")]
        public string DbHost { get; set; }
        [Propertie("network.db.port")]
        public uint DbPort { get; set; }
        [Propertie("network.db.username")]
        public string DbUserName { get; set; }
        [Propertie("network.db.password")]
        public string DbPassword { get; set; }
        [Propertie("network.db.dbname")]
        public string DbName { get; set; }
        #endregion
    }
}
