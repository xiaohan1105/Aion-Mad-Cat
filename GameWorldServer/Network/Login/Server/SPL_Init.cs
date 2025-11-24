using Common.Network.Packets.Aion;
using GameWorldServer.Config.Model;

namespace GameWorldServer.Network.Login.Server
{
    public class SPL_Init : ServerPacket
    {
        public override void WritePacket()
        {
            WriteByte(GameConfig.Instance.ServerId);
            WriteString(NetworkConfig.Instance.LoginPassword);
        }
    }
}
