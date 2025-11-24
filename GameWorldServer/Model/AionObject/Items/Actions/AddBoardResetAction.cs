using GameWorldServer.Model.AionObject.Items.Services;
using GameWorldServer.Model.Borad.Services;

namespace GameWorldServer.Model.AionObject.Items.Actions
{
    public class AddBoardResetAction : AItemAction
    {
        int m_count;

        public AddBoardResetAction(int count)
        {
            m_count = count;
        }
        public override bool CanAction(ItemUseEnv itemUseEnv)
        {
            return true;
        }
        public override void Action(ItemUseEnv itemUseEnv)
        {
            ItemService.DecreasedItem(itemUseEnv.Player, itemUseEnv.UsingItem);

            BoardService.AddReset(itemUseEnv.Player, m_count);
        }
    }
}