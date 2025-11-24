using Common.Config;
using Common.Utilities.Patterns;

namespace GameWorldServer.Config.Model
{
    public class BrokerConfig : AConfig<BrokerConfig>
    {
        public override string FilePath => ".\\config\\broker.properties";
        #region Properties
        [Propertie("game.broker.expire_time", "Broker sell item expire time in days")]
        public byte ExpireDays { get; set; }
        #endregion
    }
}
