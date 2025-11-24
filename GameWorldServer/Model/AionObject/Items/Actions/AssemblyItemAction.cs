using Common.Utilities;
using GameWorldServer.Data;
using GameWorldServer.Model.AionObject.Items.Enums;
using GameWorldServer.Model.AionObject.Items.Services;
using GameWorldServer.Model.AionObject.Items.Templates;
using GameWorldServer.Network.Aion.Server;
using System;

namespace GameWorldServer.Model.AionObject.Items.Actions
{
    public class AssemblyItemAction : AItemAction
    {
        #region Variables
        protected AssemblyItemTemplate m_assemblyItemTemplate;
        #endregion
        public AssemblyItemAction(string itemName)
        {
            if (DataManager.Instance.AssemblyItems.Contains(itemName))
            {
                m_assemblyItemTemplate = DataManager.Instance.AssemblyItems[itemName];
            }
        }

        public override bool CanAction(ItemUseEnv itemUseEnv)
        {
            if (m_assemblyItemTemplate != null && m_assemblyItemTemplate.AssembleParts != null)
            {
                foreach (var part in m_assemblyItemTemplate.AssembleParts)
                {
                    if (itemUseEnv.Player.Inventory.GetCount(part.PartItem) < part.PartItemNum)
                    {
                        return false;
                    }
                }
                return true;
            }
            return false;
        }

        public override void Action(ItemUseEnv itemUseEnv)
        {
            foreach (var part in m_assemblyItemTemplate.AssembleParts)
            {
                ItemService.DeleteItems(itemUseEnv.Player, part.PartItem, part.PartItemNum, ItemRemoveType.Use);
            }
            itemUseEnv.Player.SendPacket(new SP_SystemMessage(1401122));
            ItemService.AddNewItem(itemUseEnv.Player, m_assemblyItemTemplate.Name, 1);
            if (m_assemblyItemTemplate.PartCriticalName != null && Utility.Random.Next(1000) <= m_assemblyItemTemplate.PartCriticalProb)
            {
                ItemService.AddNewItem(itemUseEnv.Player, m_assemblyItemTemplate.PartCriticalName, 1);
            }
        }
    }
}
