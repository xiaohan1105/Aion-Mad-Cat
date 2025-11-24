using Common.Utilities;
using GameWorldServer.Model.AionObject.Items.Services;
using GameWorldServer.Model.AionObject.Items.Templates;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using GameWorldServer.Network.Aion.Server;

namespace GameWorldServer.Model.AionObject.Items.Actions
{
    public class DisassemblyAction : AItemAction
    {
        #region Variables
        protected DisassemblyItem m_disassemblyItem;
        #endregion
        #region Variables
        public DisassemblyItem DisassemblyItem => m_disassemblyItem;
        #endregion
        public DisassemblyAction(DisassemblyItem disassemblyItem)
        {
            m_disassemblyItem = disassemblyItem;
        }
        public override bool CanAction(ItemUseEnv itemUseEnv)
        {
            return true;
        }
        public override void Action(ItemUseEnv itemUseEnv)
        {
            if (m_disassemblyItem.DisassembleSetList != null)
            {
                var player = itemUseEnv.Player;
                byte itemCount = 0;
                ItemService.DecreasedItem(player, itemUseEnv.UsingItem.ObjectId);
                foreach (var setList in m_disassemblyItem.DisassembleSetList)
                {
                    if (player.Level < setList.MinLvl && player.Level > setList.MaxLvl) continue;
                    if (setList.PlayerClasses.Count > 0 && !setList.PlayerClasses.Contains(player.PlayerClass)) continue;
                    if (setList.Race != Race.All && setList.Race != player.Race) continue;
                    if (Utility.Random.Next(1000) > setList.Rate) continue;
                    if (setList.DisassemblySetList != null && setList.DisassemblySetList.DisassembleCreates != null)
                    {
                        Decompose:
                        itemCount = 0;
                        foreach (var itemList in setList.DisassemblySetList.DisassembleCreates)
                        {
                            if (Utility.Random.Next(10000) > itemList.Rate) continue;
                            ItemService.AddNewItem(player, itemList.Name, itemList.Num);
                            itemCount++;
                            break;
                        }
                        if (itemCount == 0) goto Decompose;
                    }
                }
            }
        }
        public override void CancelAction(ItemUseEnv itemUseEnv)
        {
            base.CancelAction(itemUseEnv);
            itemUseEnv.Player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_DECOMPOSE_ITEM_CANCELED(itemUseEnv.UsingItem.Template.Description.AionId));
        }
    }
}
