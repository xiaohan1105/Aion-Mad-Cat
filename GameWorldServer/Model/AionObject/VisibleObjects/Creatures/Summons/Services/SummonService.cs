using Common.Utilities;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Summons.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Enums;
using GameWorldServer.Model.World.Services;
using GameWorldServer.Network.Aion.Server;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Summons.Services
{
    public sealed class SummonService
    {
        public static bool CreateSummon(PlayerObject player, string npcName, ushort skillId, ushort skillLevel, int time)
        {
            return CreateSummon(player, npcName, skillId, skillLevel, time, out _);
        }
        public static bool CreateSummon(PlayerObject player, string npcName, ushort skillId, ushort skillLevel, int time, out SummonObject summon)
        {
            summon = null;
            if (player.PlayerController.Summon != null)
            {
                player.SendPacket(SP_SystemMessage.STR_SKILL_SUMMON_ALREADY_HAVE_A_FOLLOWER);
                return false;
            }
            summon = SpawnService.SpawnSummonNpc(player, npcName, skillId, skillLevel, time);
            return true;
        }

        public static void DoMode(SummonMode mode, SummonObject summon, uint targetObjectId = 0, UnsummonType unsummonType = UnsummonType.None)
        {
            if (summon.CreatureStats.AlreadyDespawn)
            {
                return;
            }
            if (unsummonType == UnsummonType.Command && mode != SummonMode.Release)
            {
                summon.CreatureController.CancelTask(TaskId.Despawn);
            }
            if (summon.Master == null)
            {
                summon.Controller.Delete();
                return;
            }
            summon.ChangeMode(mode, unsummonType);
        }
    }
}
