using Common.Utilities;
using GameWorldServer.Model.AionObject.Items.Services;
using GameWorldServer.Model.AionObject.Items.Templates;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Network.Aion.Server;

namespace GameWorldServer.Model.AionObject.Items.Actions
{
    public class DisassemblySelectAction : DisassemblyAction
    {
        public DisassemblySelectAction(DisassemblyItem disassemblyItem) : base(disassemblyItem)
        {

        }
        public override void Action(ItemUseEnv itemUseEnv)
        {
            if (m_disassemblyItem.DisassembleSetList != null)
            {
                var player = itemUseEnv.Player;
                foreach (var setList in m_disassemblyItem.DisassembleSetList)
                {
                    if (player.Level < setList.MinLvl && player.Level > setList.MaxLvl) continue;
                    if (setList.PlayerClasses.Count > 0 && !setList.PlayerClasses.Contains(player.PlayerClass)) continue;
                    if (setList.Race != Race.All && setList.Race != player.Race) continue;
                    if (Utility.Random.Next(1000) > setList.Rate) continue;
                    if (setList.DisassemblySetList != null && setList.DisassemblySetList.DisassembleCreates != null)
                    {
                        player.PlayerController.OnDisassemblySetList(itemUseEnv.UsingItem, setList.DisassemblySetList);
                        itemUseEnv.UsingItem.SetVar(0, setList.DisassemblySetList);
                        return;
                    }
                }
            }
        }

        public override void SetEndAnimation(ItemUseEnv itemUseEnv)
        {
            if (itemUseEnv.UsingItem.GetVar(0) != null)
                itemUseEnv.CastAnimationId = 1;
            else
                base.SetEndAnimation(itemUseEnv);
        }

        public override void CancelAction(ItemUseEnv itemUseEnv)
        {
            base.CancelAction(itemUseEnv);
            itemUseEnv.UsingItem.SetVar(0, null);
        }
        public void SelectItem(PlayerObject player, ItemObject item, byte index)
        {
            if (item == null) return;
            if (item.GetVar(0) != null && item.GetVar(0) is DisassemblySetList)
            {
                var setList = item.GetVar(0) as DisassemblySetList;

                if (setList.DisassembleCreates.Length > index && ItemService.DecreasedItem(player, item.ObjectId))
                {
                    DisassembleCreate create = setList.DisassembleCreates[index];

                    player.SendPacket(new SP_ItemCast(player.ObjectId, player.ObjectId, item.ObjectId, item.TemplateId, 0, 1));

                    ItemService.AddNewItem(player, create.Name, create.Num);

                    player.PlayerController.OnSelectedDisassemblyItem(item, index);

                    item.SetVar(0, null);
                }
            }
        }
    }
}
