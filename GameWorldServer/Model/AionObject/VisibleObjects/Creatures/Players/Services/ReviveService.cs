using GameWorldServer.Model.World.Services;
using GameWorldServer.Network.Aion.Server;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Services
{
    public sealed class ReviveService
    {
        public static void RebirthRevice(PlayerObject player)
        {
            Revive(player, 100, 100, false, 0);

            player.PlayerController.OnUpdatePlayerInfo();
            player.PlayerController.OnUpdateActiveAnimation();

            TeleportService.TeleportToBindPosition(player);
        }
        public static void BindRevice(PlayerObject player, int skillId = 0)
        {
            Revive(player, 25, 25, false, skillId);

            player.PlayerController.OnUpdatePlayerInfo();
            player.PlayerController.OnUpdateActiveAnimation();

            TeleportService.TeleportToBindPosition(player);
        }
        public static void Revive(PlayerObject player, int hpPercent, int mpPercent, bool soulsickness, int skillId)
        {
            player.PlayerStats.SetHealthPoint(hpPercent, true);
            player.PlayerStats.SetManaPoint(mpPercent, true);
            player.PlayerController.OnRevive();
        }
    }
}
