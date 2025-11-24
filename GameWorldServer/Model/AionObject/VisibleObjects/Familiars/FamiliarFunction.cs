using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Templates;
using GameWorldServer.Model.AionObject.VisibleObjects.Familiars.Services;
using GameWorldServer.Model.Expirable;
using GameWorldServer.Network.Aion.Server;
using System;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Familiars
{
    public class FamiliarFunction : IExpirable
    {
        #region Variables
        protected bool m_autoFunction;
        protected DateTime? m_expireTime;
        protected PlayerTemplate m_playerTemplate;
        #endregion
        public DateTime ExpireTime { get => m_expireTime.HasValue ? m_expireTime.Value : DateTime.MinValue; set { m_expireTime = value; m_playerTemplate.FamiliarFunctionExpireTime = value; } }
        public bool CanExpireNow => true;
        public bool AutoFunction {get => m_autoFunction; set { m_autoFunction = value; m_playerTemplate.AutoFamiliarFunction = value; } }
        public bool Active => DateTime.Now > m_expireTime;

        public FamiliarFunction(PlayerTemplate template, DateTime? expireTime, bool autoFunction)
        {
            m_playerTemplate = template;
            m_expireTime = expireTime;
            m_autoFunction = autoFunction;
        }

        public void ExpireEnd(PlayerObject player)
        {
            if (m_autoFunction)
            {
                FamiliarService.FunctionApply(player);
            }
            else
            {
                player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_FAMILIAR_MSG_FFUNCTION_END);
                m_expireTime = default;
                m_autoFunction = false;
            }
        }
    }
}
