using Common.Network.Packets.Aion;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_LunaSystem : ServerPacket
    {
        byte m_action;
        bool m_success;
        int m_itemId;
        long m_count;
        byte m_slot;
        public static SP_LunaSystem CreateCraftInfo(bool success) => new SP_LunaSystem() { m_action = 2, m_success = success };
        public static SP_LunaSystem CreateBuyMaterials() => new SP_LunaSystem() { m_action = 4 };
        public static SP_LunaSystem CreateCraftItemInfo(int itemId, long itemCount, bool success) => new SP_LunaSystem() { m_action = 3, m_itemId = itemId, m_count = itemCount, m_success = success };
        public static SP_LunaSystem CreateWardrobeItems() => new SP_LunaSystem() { m_action = 8 };
        public static SP_LunaSystem CreateWardrobeSlots() => new SP_LunaSystem() { m_action = 9 };
        public static SP_LunaSystem CreateWardrobeItem(int itemId, byte slot, bool apply) => new SP_LunaSystem() { m_action = 10, m_itemId = itemId, m_slot = slot, m_success = apply };
        public static SP_LunaSystem CreateUnk(byte action) => new SP_LunaSystem() { m_action = action };
        public override void WritePacket()
        {
            var player = Connection.AionConnection().Player;
            switch (m_action)
            {
                case 0:
                    WriteBool(false);
                    WriteInt(0);//In dungeon id
                    break;
                case 2:
                    WriteBool(!m_success);//is failed craft
                    break;
                case 3:
                    WriteBool(!m_success);//is failed craft
                    WriteShort(1);//size todo test
                    WriteInt(m_itemId);//Product item id
                    WriteLong(m_count);//Product count
                    break;
                case 4://Buy material
                    WriteBool(false);
                    break;
                case 5:
                    WriteBool(false);
                    WriteBool(false);
                    WriteBool(false);
                    break;
                case 6:
                    WriteInt(52);//Siege boost cost id
                    break;
                case 7:
                    WriteInt(55);//Siege teleport cost id
                    break;
                case 8://dorinerk's wardrobe
                    WriteBool(false);
                    WriteByte(player.Luna.WardrobeSlots);//Slot count
                    WriteShort(player.Luna.Wardrobes.Length);//Size
                    for (byte i = 0; i < player.Luna.Wardrobes.Length; i++)
                    {
                        WriteByte(i);
                        WriteInt(player.Luna.Wardrobes[i]);
                        WriteInt(0);
                        WriteInt(1);
                    }
                    break;
                case 9:
                    WriteBool(false);
                    WriteByte(player.Luna.WardrobeSlots);//Slot count
                    break;
                case 10:
                    WriteBool(m_success);//apply or unapply
                    WriteByte(m_slot);//slot
                    WriteInt(m_itemId);//item id
                    WriteInt(1);//unk
                    break;
                case 11:
                    WriteBool(false);//apply or unapply
                    WriteByte(0);//in dungion id
                    WriteInt(1);//unk
                    break;
                case 12://Open munirunerk chest
                    WriteBool(false);
                    WriteShort(0);//Size
                    break;
                case 14:
                    WriteBool(true);//is free enter
                    WriteInt(0);//in dungion id
                    break;
                case 15:
                    WriteBool(false);//is golden
                    WriteShort(0);//dice count
                    WriteBool(false);//is not first drop
                    break;
                case 16:
                    WriteBool(false);
                    WriteShort(0);//reward size
                    break;
                default:
                    break;
            }
        }
    }
}
