using AuthenticationServer.Network.Aion.Client;
using AuthenticationServer.Network.Aion.Server;
using AuthenticationServer.Network.Game.Client;
using AuthenticationServer.Network.Game.Server;
using AuthenticationServer.Network.GameWorld.Client;
using AuthenticationServer.Network.GameWorld.Server;
using Common.Network.Packets;

namespace AuthenticationServer.Network
{
    public class AuthenticationPackets : Packets
    {
        public override void Initialize()
        {
            #region Aion Client Packets
            AddClientPacket<CP_JoinWorld>(0x02);
            AddClientPacket<CP_RealmList>(0x05);
            AddClientPacket<CP_GameGuard>(0x07);
            AddClientPacket<CP_Login>(0x0B);
            AddClientPacket<CP_Reconnect>(0x08);
            #endregion

            #region Aion Server Packets
            AddServerPacket<SP_Init>(0x00);
            AddServerPacket<SP_LoginFailed>(0x01);
            AddServerPacket<SP_Login>(0x03);
            AddServerPacket<SP_RealmList>(0x04);
            AddServerPacket<SP_JoinWorldFailed>(0x05);
            AddServerPacket<SP_JoinWorld>(0x07);
            AddServerPacket<SP_GameGuard>(0x0B);
            AddServerPacket<SP_Reconnect>(0x0C);
            #endregion

            #region Game World Client
            AddClientPacket<CPG_JoinWorld>(0x1FFFF);
            AddClientPacket<CPG_Pong>(0x2FFFF);
            AddClientPacket<CPG_AccountReconnectKey>(0x3FFFF);
            AddClientPacket<CPG_AccountDisconnect>(0x4FFFF);
            AddClientPacket<CPG_Account>(0x5FFFF);
            #endregion

            #region Game World Server
            AddServerPacket<SPG_JoinWorld>(0x1FFFF);
            AddServerPacket<SPG_Ping>(0x2FFFF);
            AddServerPacket<SPG_AccountDisconnect>(0x3FFFF);
            AddServerPacket<SPG_Account>(0x4FFFF);
            #endregion
        }
    }
}
