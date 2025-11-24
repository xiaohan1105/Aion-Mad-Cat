using Common.Models.Colors;
using Common.Network.Packets.Aion;
using Common.Utilities;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_UseItem : ClientPacket
    {
        uint m_itemObjectId;
        byte m_type;
        uint m_targetItemObjectId;
        ColorRGB m_color;
        int m_syncId;
        int m_returnId;
        public override void ReadProcessPacket()
        {
            m_itemObjectId = ReadUInt();
            m_type = ReadByte();
            switch (m_type)
            {
                case 2:
                    m_targetItemObjectId = ReadUInt();//Authorize
                    break;
                case 5:
                    m_syncId = ReadInt();
                    break;
                case 6:
                    m_returnId = ReadInt();
                    break;
                case 7:
                    m_targetItemObjectId = ReadUInt();
                    m_color = ReadColor();
                    break;
                default:
                    break;
            }
        }

        public override void RunProcessPacket()
        {
            Log.Chat($"use item type: {m_type}");
            var player = Connection.AionConnection().Player;
            switch (m_type)
            {
                case 0:
                    if (m_itemObjectId == 0) player.PlayerController.CancelCast();
                    else goto default;
                    break;
                case 2:
                    player.PlayerController.UseEnchantmentItem(m_itemObjectId, m_targetItemObjectId);
                    break;
                case 6:
                    player.PlayerController.UseMultiReturnItem(m_itemObjectId, m_returnId);
                    break;
                case 7:
                    player.PlayerController.UseDyeItem(m_itemObjectId, m_targetItemObjectId, m_color);
                    break;
                default:
                    player.PlayerController.UseItem(m_itemObjectId, m_targetItemObjectId);
                    break;
            }
        }
    }
}
