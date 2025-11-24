using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.Items.Actions;
using GameWorldServer.Model.AionObject.Items.Templates;

namespace GameWorldServer.Network.Aion.Client
{
    internal class CP_SelectDisassemblyItem : ClientPacket
    {
        uint m_itemObjectId;
        byte m_index;
        public override void ReadProcessPacket()
        {
            m_itemObjectId = ReadUInt();
            ReadUInt();
            m_index = ReadByte();
        }
        public override void RunProcessPacket()
        {
            var player = Connection.AionConnection().Player;
            var item = player.Inventory[m_itemObjectId];
            if (item != null && item.Template.ItemAction is DisassemblySelectAction && item.GetVar(0) is DisassemblySetList)
            {
                ((DisassemblySelectAction)item.Template.ItemAction).SelectItem(player, item, m_index);
            }
        }
    }
}
