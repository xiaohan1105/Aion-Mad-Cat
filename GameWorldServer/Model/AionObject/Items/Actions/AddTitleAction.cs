using GameWorldServer.Model.AionObject.Items.Enums;
using GameWorldServer.Model.AionObject.Items.Services;
using GameWorldServer.Model.Titles.Services;
using GameWorldServer.Network.Aion.Server;
using System;
using System.Collections.Generic;
using System.Text;

namespace GameWorldServer.Model.AionObject.Items.Actions
{
    public class AddTitleAction : AItemAction
    {
        #region Variables
        protected short m_titleId;
        protected int m_timeSec;
        #endregion
        #region Properties
        public override bool EndCastOnly => true;
        #endregion
        public AddTitleAction(short titleId, int second)
        {
            m_titleId = titleId;
            m_timeSec = second;
        }

        public override bool CanAction(ItemUseEnv itemUseEnv)
        {
            if (itemUseEnv.Player.Titles.Contains(m_titleId))
            {
                itemUseEnv.Player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_TOOLTIP_LEARNED_TITLE);
                return false;
            }
            return true;
        }
        public override void Action(ItemUseEnv itemUseEnv)
        {
            if (TitleService.AddTitle(itemUseEnv.Player, m_titleId, false, m_timeSec))
            {
                itemUseEnv.Player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_USE_ITEM(itemUseEnv.UsingItem.Template.Description.AionId));
                ItemService.DeleteItem(itemUseEnv.Player, itemUseEnv.UsingItem.ObjectId, ItemRemoveType.Use);
            }
        }
    }
}
