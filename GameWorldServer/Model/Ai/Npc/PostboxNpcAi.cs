using GameWorldServer.Model.Ai.Attributes;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;

namespace GameWorldServer.Model.Ai.Npc
{
    [AiName("postbox")]
    public class PostboxNpcAi : BlankNpcAi
    {
        protected override void OnTalkedByUserEvent(AiEnv env)
        {
            NpcOwner.NpcController.DisabledDefaultDialog = true;
            var player = env.EventTarget as PlayerObject;
            if (player != null)
            {
                player.ShowHtmlPage(18);//Mail
                player.PlayerController.OnMails(false);
            }
        }
    }
}
