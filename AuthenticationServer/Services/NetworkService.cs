using AuthenticationServer.Network;
using AuthenticationServer.Network.Aion;
using AuthenticationServer.Network.Game;
using Common.Models;
using Common.Network;
using Common.Network.Packets;
using Common.Startup;
using Common.Startup.Attributes;
using Common.Startup.Enums;
using Common.Utilities;
using Common.Utilities.Patterns;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Net.Sockets;

namespace AuthenticationServer.Services
{
    [Startup(StartupType.Network)]
    public class NetworkService : Singleton<NetworkService>, IStartup
    {
        public NetworkService()
        {
            AionListener = new AuthenticationListener();
            Packets.Instance = new AuthenticationPackets();
            LoggedInAccounts = new ConcurrentDictionary<int, Account>();
            GameServerConnections = new Dictionary<byte, GameServerConnection>();
        }

        AuthenticationListener AionListener;
        GameWorldListener GameWorldListener;
        AuthenticationConnection AionPreAlloc;
        GameServerConnection GameWorldPreAlloc;
        ConcurrentDictionary<int, Account> LoggedInAccounts;
        Dictionary<byte, GameServerConnection> GameServerConnections;
        public void Initialize()
        {
            Start();
        }
        public void Start()
        {
            Packets.Instance.Initialize();

            StartGameWorld(RealmService.Instance.RealmTable.Port);

            AionListener.Start();
            BeginAionAccept();
        }
        void StartGameWorld(int port)
        {
            GameWorldListener = new GameWorldListener(port);
            GameWorldListener.Start();
            BeginGameWorldAccept();
            Log.Info($"Started listening Game world server on port: {port}");
        }
        public bool LoginAccount(Account account)
        {
            if (!LoggedInAccounts.ContainsKey(account.Id))
            {
                LoggedInAccounts.TryAdd(account.Id, account);
                return true;
            }
            else
            {
                LoggedInAccounts.TryRemove(account.Id, out _);
                return false;
            }
        }
        public void LogoutAccount(int accountId)
        {
            if (LoggedInAccounts.ContainsKey(accountId))
            {
                LoggedInAccounts.TryRemove(accountId, out _);
            }
        }
        public Account GetLoggedInAccount(int accountId)
        {
            if (LoggedInAccounts.ContainsKey(accountId))
            {
                return LoggedInAccounts[accountId];
            }
            return null;
        }
        public void UpdateServerId(byte serverId, int accountId)
        {
            var account = GetLoggedInAccount(accountId);
            account.DefaultServerId = serverId;
        }
        public void AddGameServer(byte serverId, Connection connection)
        {
            if(!GameServerConnections.ContainsKey(serverId))
            {
                GameServerConnections.Add(serverId, connection as GameServerConnection);
            }
        }

        public GameServerConnection GetServerConnection(byte serverId)
        {
            if(GameServerConnections.ContainsKey(serverId))
            {
                return GameServerConnections[serverId];
            }
            return null;
        }
        public IEnumerable<GameServerConnection> GetGameServerConnections()
        {
            return GameServerConnections.Values;
        }
        public void RemoveGameServer(byte serverId)
        {
            GameServerConnections.Remove(serverId);
            foreach (var account in LoggedInAccounts)
            {
                if (account.Value.DefaultServerId == serverId)
                    LoggedInAccounts.TryRemove(account.Key, out _);
            }
        }

        void BeginAionAccept()
        {
            AionPreAlloc = new AuthenticationConnection(null);
            AionListener.BeginAcceptTcpClient(new AsyncCallback(EndAionAccept), AionListener);
        }
        void EndAionAccept(IAsyncResult ar)
        {
            TcpListener lsn = (TcpListener)ar.AsyncState;
            TcpClient client = lsn.EndAcceptTcpClient(ar);

            AionPreAlloc.SetClient(client);
            AionPreAlloc.OnConnect();

            BeginAionAccept();
        }
        void BeginGameWorldAccept()
        {
            GameWorldPreAlloc = new GameServerConnection(null);
            GameWorldListener.BeginAcceptTcpClient(new AsyncCallback(EndGameWorldAccept), GameWorldListener);
        }
        void EndGameWorldAccept(IAsyncResult ar)
        {
            TcpListener lsn = (TcpListener)ar.AsyncState;
            TcpClient client = lsn.EndAcceptTcpClient(ar);

            GameWorldPreAlloc.SetClient(client);
            GameWorldPreAlloc.OnConnect();

            BeginGameWorldAccept();
        }
    }
}
