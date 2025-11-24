using GameWorldServer.Data;
using GameWorldServer.Model.AionObject.Items.Enums;
using GameWorldServer.Model.AionObject.Items.Services;
using System;

namespace GameWorldServer.Model.AionObject.Items.Actions
{
    public class MultiReturnAction : AItemAction
    {
        #region Variables
        protected int m_returnIndex;
        #endregion
        public MultiReturnAction(int returnIndex)
        {
            m_returnIndex = returnIndex;
        }
        public override bool CanAction(ItemUseEnv itemUseEnv)
        {
            if (itemUseEnv.UsingItem.Template.MultiReturnTemplate == null) return false;
            if (itemUseEnv.UsingItem.Template.MultiReturnTemplate.ReturnLocations.Length <= m_returnIndex) return false;
            return true;
        }
        public override void Action(ItemUseEnv itemUseEnv)
        {

        }
    }
}
