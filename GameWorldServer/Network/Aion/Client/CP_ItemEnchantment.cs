using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.Items.Enums;
using GameWorldServer.Model.AionObject.Items.ItemStones.Enums;
using GameWorldServer.Model.AionObject.Items.Services;
using System;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_ItemEnchantment : ClientPacket
    {
        #region Variables
        protected EnchantmentAction m_action;
        protected bool m_manastoneSlot;
        protected uint m_targetObjectId;

        protected uint m_stoneObjectId;
        protected int m_materialItemId;

        protected byte m_slotNum;
        #endregion
        public override void ReadProcessPacket()
        {
            m_action = (EnchantmentAction)ReadByte();
            m_manastoneSlot = ReadBool();
            m_targetObjectId = ReadUInt();
            switch (m_action)
            {
                case EnchantmentAction.Enchant:
                case EnchantmentAction.AddManastone:
                case EnchantmentAction.AddGodstone:
                    m_stoneObjectId = ReadUInt();
                    m_materialItemId = ReadInt();
                    break;
                case EnchantmentAction.RemoveManastone:
                    m_slotNum = ReadByte();
                    ReadByte();
                    ReadShort();
                    ReadUInt();//TODO
                    break;
                default:
                    break;
            }
        }
        public override void RunProcessPacket()
        {
            var player = Connection.AionConnection().Player;
            switch (m_action)
            {
                case EnchantmentAction.Enchant:
                    player.PlayerController.UseEnchantmentItem(m_stoneObjectId, m_targetObjectId, m_materialItemId);
                    break;
                case EnchantmentAction.AddManastone:
                    player.PlayerController.UseManastoneItem(m_stoneObjectId, m_targetObjectId, m_manastoneSlot, m_materialItemId);
                    break;
                case EnchantmentAction.RemoveManastone://TODO
                    break;
                case EnchantmentAction.AddGodstone:
                    player.PlayerController.UseGodstoneItem(m_stoneObjectId, m_targetObjectId);
                    break;
                default:
                    break;
            }
        }
    }
}
