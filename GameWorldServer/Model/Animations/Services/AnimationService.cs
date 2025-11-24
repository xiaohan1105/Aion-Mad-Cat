using GameWorldServer.Data;
using GameWorldServer.Database;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Animations.Enums;
using GameWorldServer.Model.Animations.Templates;
using GameWorldServer.Network.Aion.Server;
using GameWorldServer.Tasks.Manager;
using System;

namespace GameWorldServer.Model.Animations.Services
{
    public sealed class AnimationService
    {
        public static bool AddAnimation(PlayerObject player, string animName, int timeSec = 0)
        {
            if (!DataManager.Instance.CustomAnimations.Contains(animName)) return false;
            var template = DataManager.Instance.CustomAnimations[animName];
            return AddAnimation(player, template, timeSec);
        }
        public static bool AddAnimation(PlayerObject player, short animId, int timeSec = 0)
        {
            if (!DataManager.Instance.CustomAnimations.Contains(animId)) return false;
            var template = DataManager.Instance.CustomAnimations[animId];
            return AddAnimation(player, template, timeSec);
        }
        public static bool AddAnimation(PlayerObject player, CustomAnimationTemplate template, int minutes = 0)
        {
            var anims = player.Animations;
            PlayerAnimation newAnim;
            if (!anims.AddAnimation(template, minutes, out newAnim))
            {
                player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_MSG_CUSTOMANIMATION_ALREADY_HAS_MOTION);
                return false;
            }
            
            if (newAnim.DispearTime.HasValue && newAnim.DispearTime.Value != DateTime.MinValue)
                ExpirableTaskManager.Instance.Add(newAnim, player);

            player.PlayerController.OnAddAnimation(newAnim);

            return true;
        }

        public static void RemoveAnimation(PlayerObject player, short id)
        {
            var anim = player.Animations;
            PlayerAnimation removedAnim;
            if (anim.Remove(id, out removedAnim))
            {
                player.PlayerController.OnRemoveAnimation(removedAnim);
                GameDbCollection.Instance.Animations.RemoveObject(removedAnim.DBPlayerAnimation);
            }
        }
        public static void SetActiveAnimation(PlayerObject player, short animationId, AnimType type)
        {
            var anim = player.Animations[animationId];

            player.Animations.SetActive(animationId, type);

            player.PlayerController.OnSetActiveAnimation(anim, type);
            player.PlayerController.OnUpdateActiveAnimation();
        }
    }
}
