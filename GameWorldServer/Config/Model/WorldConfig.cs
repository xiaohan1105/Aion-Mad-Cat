using Common.Config;
using Common.Utilities.Patterns;

namespace GameWorldServer.Config.Model
{
    public class WorldConfig : AConfig<WorldConfig>
    {
        public override string FilePath => ".\\config\\world.properties";
        #region Properties
        [Propertie("world.level.channels", "World level has channels")]
        public bool Channels { get; set; }
        [Propertie("world.level.checksurfacez", "Check world level Z surface")]
        public bool CheckSurfaceZ { get; set; }
        #endregion
    }
}
