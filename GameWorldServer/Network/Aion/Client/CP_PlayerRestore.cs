using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Services;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_PlayerRestore : ClientPacket
    {
        int m_keyWorld2;
        uint m_playerId;
        public override void ReadProcessPacket()
        {
            m_keyWorld2 = ReadInt();
            m_playerId = ReadUInt();
        }

        public override void RunProcessPacket()
        {
            if (Connection.Account.SessionKey.KeyWorld2 == m_keyWorld2)
            {
                PlayerService.RestoreCharacter(Connection.Account, m_playerId);
            }
        }
    }
}
