using GameWorldServer.Model.AionObject.Items.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Requests;
using GameWorldServer.Network.Aion.Server;

namespace GameWorldServer.Model.AionObject.Items.Requests
{
    public class ItemSoulBindRequest : ARequestResponseHandler
    {
        #region Variables
        protected ItemObject m_item;
        protected EquipmentSlot m_slot;
        #endregion
        public ItemSoulBindRequest(PlayerObject player, ItemObject item, EquipmentSlot slot) : base(player)
        {
            m_item = item;
            m_slot = slot;
        }

        protected override void Accept(PlayerObject responser)
        {
            responser.PlayerController.UseSoulBindItem(m_item, m_slot);
        }

        protected override void Deny(PlayerObject responser)
        {
            responser.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_SOUL_BOUND_ITEM_CANCELED(m_item.Template.Description.AionId));
        }
    }
}
