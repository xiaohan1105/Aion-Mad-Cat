using GameWorldServer.Data;
using GameWorldServer.Model.AionObject.Items.Enums;
using GameWorldServer.Model.AionObject.Items.Services;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Services;
using GameWorldServer.Network.Aion.Server;

namespace GameWorldServer.Model.AionObject.Items.Actions
{
    public class AddExpAction : AItemAction
    {
        #region Variables
        protected long m_value;
        protected bool m_percent;
        #endregion
        public AddExpAction(long value, bool percent)
        {
            m_value = value;
            m_percent = percent;
        }
        public override bool CanAction(ItemUseEnv itemUseEnv)
        {
            long addedExp = (long)(m_percent ? (DataManager.Instance.PlayerExperienceSet.GetLevelMaxExp((byte)(itemUseEnv.Player.Level + 1), itemUseEnv.Player.Race) - DataManager.Instance.PlayerExperienceSet.GetLevelMaxExp(itemUseEnv.Player.Level, itemUseEnv.Player.Race)) * (m_value / 100f) : m_value);
            if (itemUseEnv.Player.Experience + addedExp > DataManager.Instance.PlayerExperienceSet.GetLevelMaxExp(DataManager.Instance.PlayerExperienceSet.MaxLevel, itemUseEnv.Player.Race))
            {
                return false;
            }
            return true;
        }
        public override void Action(ItemUseEnv itemUseEnv)
        {
            ItemService.DeleteItem(itemUseEnv.Player, itemUseEnv.UsingItem.ObjectId, ItemRemoveType.Use);

            long addedExp = (long)(m_percent ? (DataManager.Instance.PlayerExperienceSet.GetLevelMaxExp((byte)(itemUseEnv.Player.Level + 1), itemUseEnv.Player.Race) - DataManager.Instance.PlayerExperienceSet.GetLevelMaxExp(itemUseEnv.Player.Level, itemUseEnv.Player.Race)) * (m_value / 100f) : m_value);
            PlayerService.PlayerAddExp(itemUseEnv.Player, addedExp);
            itemUseEnv.Player.SendPacket(SP_SystemMessage.STR_GET_EXP_DESC(itemUseEnv.UsingItem.Template.Description.AionId, addedExp));
        }
    }
}
