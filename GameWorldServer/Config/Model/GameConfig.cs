using Common.Config;
using Common.Utilities.Patterns;

namespace GameWorldServer.Config.Model
{
    public class GameConfig : AConfig<GameConfig>
    {
        public override string FilePath => ".\\config\\game.properties";
        #region Properties
        [Propertie("game.server.id", "Game server Id")]
        public byte ServerId { get; set; }
        [Propertie("game.world.time", "Game time")]
        public int GameTime { get; set; }
        [Propertie("game.player.lvl", "Game player max lvl")]
        public byte MaxPlayerLvl { get; set; }
        #endregion
    }
}
