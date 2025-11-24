using Common.Models.Colors;
using GameWorldServer.Data;
using GameWorldServer.Model.AionObject.Items.Enums;
using GameWorldServer.Model.AionObject.Items.Services;
using System;

namespace GameWorldServer.Model.AionObject.Items.Actions
{
    public class DyeingAction : AItemAction
    {
        #region Variables
        protected ColorRGB m_color;
        protected int m_minute;
        #endregion
        public DyeingAction(ColorRGB color, int minute)
        {
            m_color = color;
            m_minute = minute;
        }
        public override bool CanAction(ItemUseEnv itemUseEnv)
        {
            var modelTemplate = DataManager.Instance.ItemTemplates[itemUseEnv.TargetItem.ModelId];
            return modelTemplate?.CanDye ?? false;
        }

        public override void Action(ItemUseEnv itemUseEnv)
        {
            itemUseEnv.TargetItem.Color = (ColorRGBA)m_color;
            if (m_minute > 0)
                itemUseEnv.TargetItem.ColorExpires = DateTime.Now.AddMinutes(m_minute);

            ItemService.UpdateItem(itemUseEnv.Player, itemUseEnv.TargetItem);

            if (itemUseEnv.TargetItem.Equiped)
                itemUseEnv.Player.PlayerController.OnUpdateAppearance();

            ItemService.DeleteItem(itemUseEnv.Player, itemUseEnv.UsingItem.ObjectId, ItemRemoveType.Use);
        }
    }
}
