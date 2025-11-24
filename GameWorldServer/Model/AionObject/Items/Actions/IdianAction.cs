using Common.Utilities;
using GameWorldServer.Database;
using GameWorldServer.Model.AionObject.Items.Enums;
using GameWorldServer.Model.AionObject.Items.ItemStones;
using GameWorldServer.Model.AionObject.Items.Services;
using GameWorldServer.Model.AionObject.Items.Templates;
using GameWorldServer.Model.World.Services;
using GameWorldServer.Network.Aion.Server;

namespace GameWorldServer.Model.AionObject.Items.Actions
{
    public class IdianAction : AItemAction
    {
        #region Variables
        protected long m_price;
        #endregion
        public override int CastingDelay => 0;
        public IdianAction()
        {

        }
        public override bool CanAction(ItemUseEnv itemUseEnv)
        {
            if (!itemUseEnv.TargetItem.Template.CanPolish) return false;

            m_price = PricesService.Instance.GetIdianGodstonePrice(itemUseEnv.Player.Race, itemUseEnv.TargetItem);
            if (itemUseEnv.Player.Inventory.Kinah < m_price)
            {
                itemUseEnv.Player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_MSG_NOT_ENOUGH_KINA(m_price));
                return false;
            }
            return true;
        }

        public override void Action(ItemUseEnv itemUseEnv)
        {
            ItemService.DecreasedItem(itemUseEnv.Player, itemUseEnv.UsingItem);

            ItemService.RemoveKinah(itemUseEnv.Player, m_price);

            RandomAttrGroup group = null;

            for (int i = 0; i < itemUseEnv.UsingItem.Template.PolishBonusSetlist.RandomAttrGroups.Length; i++)
            {
                if (Utility.Probability(itemUseEnv.UsingItem.Template.PolishBonusSetlist.RandomAttrGroups[i].Prob, 10000))
                {
                    group = itemUseEnv.UsingItem.Template.PolishBonusSetlist.RandomAttrGroups[i];
                    break;
                }
            }
            if (group == null)
                group = itemUseEnv.UsingItem.Template.PolishBonusSetlist.RandomAttrGroups[0];

            if (itemUseEnv.TargetItem.Idianstone == null)
                itemUseEnv.TargetItem.Idianstone = new ItemIdianstone(itemUseEnv.TargetItem, itemUseEnv.UsingItem.Template, group.AttrGroupId);
            else
            {
                itemUseEnv.TargetItem.UnapplyIdianstone(itemUseEnv.Player);

                itemUseEnv.TargetItem.Idianstone.Template = itemUseEnv.UsingItem.Template;
                itemUseEnv.TargetItem.Idianstone.GroupId = group.AttrGroupId;
                itemUseEnv.TargetItem.Idianstone.PolishCharge = ItemIdianstone.DefaultPolishCharge;
            }

            ItemService.UpdateItem(itemUseEnv.Player, itemUseEnv.TargetItem, ItemUpdateType.StatsChange);

            itemUseEnv.TargetItem.ApplyIdianstone(itemUseEnv.Player);

            itemUseEnv.Player.PlayerStats.UpdateStatInfo();
        }
    }
}
