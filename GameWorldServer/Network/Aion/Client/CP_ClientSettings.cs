using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_ClientSettings : ClientPacket
    {
        protected byte m_type;
        protected byte[] m_data;
        protected int m_size;

        public override void ReadProcessPacket()
        {
            m_type = ReadByte();
            ReadShort();
            m_size = ReadShort();
            m_data = ReadBytes(m_size);
        }

        public override void RunProcessPacket()
        {
            PlayerObject player = ((AionClientConnection)Connection).Player;
            switch (m_type)
            {
                case 0:
                    player.ClientSetting.UiSetting = m_data;
                    break;
                case 1:
                    player.ClientSetting.Shortcuts = m_data;
                    break;
                case 2:
                    player.ClientSetting.HouseBuddies = m_data;
                    break;
            }
        }
    }
}
