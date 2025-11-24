using Common.Helpers;
using GameWorldServer.Helpers;
using GameWorldServer.Model.Ai.Attributes;
using GameWorldServer.Model.Ai.Npc.Requests;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Network.Aion.Server;

namespace GameWorldServer.Model.Ai.Npc
{
    [AiName("resurrect")]
    public class ResurrectNpcAi : BlankNpcAi
    {
        protected override void OnTalkedByUserEvent(AiEnv env)
        {
            NpcOwner.NpcController.DisabledDefaultDialog = true;
            var player = env.EventTarget as PlayerObject;
            if (player.BindPosition.WorldId == player.WorldPosition.WorldId && MathHelper.GetDistance(player.BindPosition.Position, player.WorldPosition.Position) < 20)
            {
                player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_ALREADY_REGISTER_THIS_RESURRECT_POINT);
                return;
            }
            //TODO Race check
            if (GameMathHelper.GetDistance(Owner, player) > 15)
            {
                player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_CANNOT_REGISTER_RESURRECT_POINT_FAR_FROM_NPC);
                return;
            }
            var request = new PlayerBindPositionRequest(Owner);
            player.PlayerController.Request(SP_QuestionDialog.STR_ASK_REGISTER_RESURRECT_POINT, request, 0, "price!!!");
        }
    }
}
