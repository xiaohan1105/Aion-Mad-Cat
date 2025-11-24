using Common.Network.Packets.Aion;
using GameWorldServer.Model.Luna.Services;
using GameWorldServer.Network.Aion.Server;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_LunaSystem : ClientPacket
    {
        byte m_action;
        int m_indunId;
        int m_recipeId;
        int m_materialId;
        long m_materialCount;
        int m_teleportId;
        byte m_slot;
        uint m_itemObjectId;
        bool m_removeAppearance;
        public override void ReadProcessPacket()
        {
            m_action = ReadByte();
            switch (m_action)
            {
                case 0:
                    m_indunId = ReadInt();
                    var unk = ReadByte();
                    break;
                case 2:
                    m_recipeId = ReadInt();
                    break;
                case 4:
                    m_materialId = ReadInt();
                    m_materialCount = ReadLong();
                    break;
                case 6:
                case 7:
                    m_teleportId = ReadInt();
                    break;
                case 10:
                    m_slot = ReadByte();
                    m_itemObjectId = ReadUInt();
                    break;
                case 11:
                    m_slot = ReadByte();
                    m_itemObjectId = ReadUInt();
                    m_removeAppearance = ReadBool();
                    break;
                case 14:
                    m_indunId = ReadInt();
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
                case 0:
                    break;
                case 2:
                    LunaService.Instance.Craft(player, m_recipeId);
                    break;
                case 3:
                    LunaService.Instance.CraftBox(player);
                    break;
                case 4:
                    LunaService.Instance.BuyCraftMaterials(player, m_materialId, m_materialCount);
                    break;
                case 5:
                    Connection.SendPacket(SP_LunaSystem.CreateUnk(m_action));
                    break;
                case 8:
                    player.PlayerController.OnUpdateLunaWardrobeItems();
                    break;
                case 9:
                    LunaService.Instance.WardrobeExtendSlot(player);
                    break;
                case 10:
                    LunaService.Instance.WardrobeAction(player, m_slot, m_itemObjectId);
                    break;
                case 11:
                    LunaService.Instance.WardrobeAppearance(player, m_slot, m_itemObjectId, m_removeAppearance);
                    break;
                default:
                    break;
            }
        }
    }
}
