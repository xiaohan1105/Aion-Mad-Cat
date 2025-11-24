using GameWorldServer.Model.AionObject.Items.Services;
using GameWorldServer.Model.Borad.Services;

namespace GameWorldServer.Model.AionObject.Items.Actions
{
    public class AddBoardDiceAction : AItemAction
    {
        int m_count;

        public AddBoardDiceAction(int count)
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

            BoardService.AddDice(itemUseEnv.Player, m_count);
        }
    }
}
