using GameWorldServer.Model.AionObject.Items.Services;
using GameWorldServer.Model.Animations.Services;
using GameWorldServer.Model.Animations.Templates;
using GameWorldServer.Network.Aion.Server;
using System.Linq;

namespace GameWorldServer.Model.AionObject.Items.Actions
{
    public class AddAnimationAction : AItemAction
    {
        #region Variables
        CustomAnimationTemplate[] m_animations;
        int m_minutes;
        #endregion
        public AddAnimationAction(int minutes, params CustomAnimationTemplate[] animations)
        {
            m_minutes = minutes;
            m_animations = animations;
        }
        public override bool CanAction(ItemUseEnv itemUseEnv)
        {
            if (m_animations.Any(a => itemUseEnv.Player.Animations.Contains((short)(a?.Id ?? 0))))
            {
                itemUseEnv.Player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_MSG_CUSTOMANIMATION_ALREADY_HAS_MOTION);
                return false;
            }
            return true;
        }
        public override void Action(ItemUseEnv itemUseEnv)
        {
            ItemService.DeleteItem(itemUseEnv.Player, itemUseEnv.UsingItem.ObjectId);
            foreach (var animation in m_animations)
            {
                if (animation == null) continue;
                AnimationService.AddAnimation(itemUseEnv.Player, animation, m_minutes);
            }
            itemUseEnv.Player.PlayerController.OnUpdateActiveAnimation();
        }
    }
}
