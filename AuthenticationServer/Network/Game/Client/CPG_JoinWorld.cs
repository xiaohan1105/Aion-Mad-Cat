using AuthenticationServer.Network.Game;
using AuthenticationServer.Network.GameWorld.Server;
using AuthenticationServer.Services;
using Common.Network.Packets.Aion;
using Common.Utilities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace AuthenticationServer.Network.GameWorld.Client
{
    public class CPG_JoinWorld : ClientPacket
    {
        byte _serverId;
        string _password;
        public override void ReadProcessPacket()
        {
            _serverId = ReadByte();
            _password = ReadString();
        }

        public override void RunProcessPacket()
        {
            if (RealmService.Instance.IsValid(_serverId, _password))
            {
                ((GameServerConnection)Connection).StartPing();
                ((GameServerConnection)Connection).ServerId = _serverId;
                RealmService.Instance.SetServerStatus(_serverId, true);
                NetworkService.Instance.AddGameServer(_serverId, Connection);
            }
            else
            {
                Connection.Close();
            }
        }
    }
}
