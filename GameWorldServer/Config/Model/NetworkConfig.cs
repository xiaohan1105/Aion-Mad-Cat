using Common.Config;
using Common.Utilities.Patterns;

namespace GameWorldServer.Config.Model
{
    public class NetworkConfig : AConfig<NetworkConfig>
    {
        public override string FilePath => ".\\config\\network.properties";
        #region Properties
        [Propertie("network.aion.host")]
        public string ServerHost { get; set; }
        [Propertie("network.aion.port")]
        public int ServerPort { get; set; }
        #region Login server
        [Propertie("network.login.host")]
        public string LoginHost { get; set; }
        [Propertie("network.login.port")]
        public int LoginPort { get; set; }

        [Propertie("network.login.password")]
        public string LoginPassword { get; set; }
        #endregion
        #endregion
    }
}
