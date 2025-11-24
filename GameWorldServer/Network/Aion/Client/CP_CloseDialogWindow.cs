using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_CloseDialogWindow : ClientPacket
    {
        uint m_targetObjectId;
        public override void ReadProcessPacket()
        {
            m_targetObjectId = ReadUInt();
        }

        public override void RunProcessPacket()
        {
            var player = ((AionClientConnection)Connection).Player;

            if (player.NearbyList.Contains(m_targetObjectId))
            {
                var visibleObject = player.NearbyList[m_targetObjectId];
                if (visibleObject is NpcObject)
                {
                    ((NpcObject)visibleObject).CreatureController.OnDialogClose(player);
                }
            }
        }
    }
}
