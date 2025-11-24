using GameWorldServer.Data;
using GameWorldServer.Database.Model;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Animations.Services;
using GameWorldServer.Model.Animations.Templates;
using GameWorldServer.Model.Expirable;
using GameWorldServer.Network.Aion.Server;
using System;

namespace GameWorldServer.Model.Animations
{
    public class PlayerAnimation : IExpirable
    {
        #region Variables
        protected DBPlayerAnimation m_dBPlayerAnimation;
        protected CustomAnimationTemplate m_template;
        #endregion
        #region Properties
        public DBPlayerAnimation DBPlayerAnimation => m_dBPlayerAnimation;
        public uint PlayerId => m_dBPlayerAnimation.PlayerId;
        public short Id => m_dBPlayerAnimation.Id;
        public bool Active { get => m_dBPlayerAnimation.Active; set => m_dBPlayerAnimation.Active = value;}
        public DateTime? DispearTime => m_dBPlayerAnimation.DispearTime;
        public int RemainingTime => (DispearTime.HasValue && DispearTime != DateTime.MinValue) ? (DispearTime.Value - DateTime.Now).Seconds : 0;
        public CustomAnimationTemplate Template => m_template;
        public DateTime ExpireTime => m_dBPlayerAnimation.DispearTime.Value;
        public bool CanExpireNow => true;
        #endregion
        public PlayerAnimation(DBPlayerAnimation dBPlayerAnimation)
        {
            m_dBPlayerAnimation = dBPlayerAnimation;
            m_template = DataManager.Instance.CustomAnimations[dBPlayerAnimation.Id];
        }

        public PlayerAnimation(uint playerId, CustomAnimationTemplate template, DateTime? dispearTime)
        {
            m_dBPlayerAnimation = new DBPlayerAnimation(playerId, (short)template.Id, dispearTime);
            m_template = template;
        }

        public void ExpireEnd(PlayerObject player)
        {
            AnimationService.RemoveAnimation(player, Id);
            player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_MSG_DELETE_CASH_CUSTOMANIMATION_BY_TIMEOUT(""));//TODO Msg
        }
    }
}
