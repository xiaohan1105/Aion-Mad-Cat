using Common.Config;
using Common.Utilities.Patterns;

namespace GameWorldServer.Config.Model
{
    public class GatherConfig : AConfig<GatherConfig>
    {
        public override string FilePath => ".\\config\\gather.properties";
        #region Properties
        [Propertie("gather.chance.purple")]
        public byte PurpleChance { get; set; }
        [Propertie("gather.chance.blue")]
        public byte BlueChance { get; set; }
        [Propertie("gather.chance.instant")]
        public byte InstantChance { get; set; }
        #endregion
    }
}
