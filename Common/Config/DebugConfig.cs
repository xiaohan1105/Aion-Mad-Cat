using Common.Utilities.Patterns;

namespace Common.Config
{
    public class DebugConfig : AConfig<DebugConfig>
    {
        public override string FilePath => ".\\config\\debug.properties";
        #region Properties
        [Propertie("application.debug.enabled")]
        public bool Enabled { get; set; }
        #endregion
    }
}
