using Common.Models;
using Common.Network;
using Common.Network.Packets;
using Common.Startup;
using Common.Startup.Attributes;
using Common.Startup.Enums;
using Common.Tasks;
using Common.Utilities;
using Common.Utilities.Patterns;
using GameWorldServer.Config.Model;
using GameWorldServer.Network.Aion.Server;
using GameWorldServer.Network.Login;
using GameWorldServer.Network.Login.Server;
using GameWorldServer.Network.Packet;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Threading;

namespace GameWorldServer.Network.Aion.Services
{
    [Startup(StartupType.Network)]
    public class NetworkService : Singleton<NetworkService>, IStartup
    {
        #region Variables
        protected WorldListener m_listener;

        protected LoginConnection m_loginConnection;
        protected SimpleTask m_loginConnectionTask;
        protected AionClientConnection m_aionPreAlloc;

        protected Dictionary<int, Account> m_logginedAccounts;
        protected Dictionary<int, Account> m_loginRequests;
        #endregion
        #region Properties
        public LoginConnection LoginConnection => m_loginConnection;

        public StartupType StartupType => StartupType.Other;
        #endregion
        public NetworkService()
        {
            m_listener = new WorldListener();
            Packets.Instance = new GamePackets();
            m_loginRequests = new Dictionary<int, Account>();
            m_logginedAccounts = new Dictionary<int, Account>();
            m_loginConnectionTask = ThreadPoolManager.Schedule("Connecting Login", () => ConnectionLoginTask(), 10, 0, false);
        }

        public void Start()
        {
            Packets.Instance.Initialize();

            ConnectingLogin();

            m_listener.Start();
            BeginAccept();
        }
        public void Stop()
        {
            m_listener.Stop();
            m_aionPreAlloc.Close();
            m_loginConnection?.Close();

            foreach (var account in m_logginedAccounts.Values)
            {
                account.Connection.Close();
            }
        }
        void BeginAccept()
        {
            m_aionPreAlloc = new AionClientConnection(null);
            m_listener.BeginAcceptTcpClient(new AsyncCallback(EndAccept), m_listener);
        }
        void EndAccept(IAsyncResult ar)
        {
            TcpListener lsn = (TcpListener)ar.AsyncState;
            TcpClient client = lsn.EndAcceptTcpClient(ar);

            m_aionPreAlloc.SetClient(client);
            m_aionPreAlloc.OnConnect();

            BeginAccept();
        }
        /// <summary>
        /// 
        /// </summary>
        public void ConnectingLogin()
        {
            if (!m_loginConnectionTask.Activated)
                m_loginConnectionTask.Activate();
        }
        void ConnectionLoginTask()
        {
            while (true)
            {
                try
                {
                    Log.Info("Connecting to LoginServer: " + NetworkConfig.Instance.LoginHost + ":" + NetworkConfig.Instance.LoginPort);

                    m_loginConnection = new LoginConnection(new TcpClient(NetworkConfig.Instance.LoginHost, NetworkConfig.Instance.LoginPort));
                    m_loginConnection.OnConnect();

                    Log.Info("Connected to LoginServer!");

                    m_loginConnectionTask.Deactivate();
                    return;
                }
                catch (Exception)
                {
                    Log.Warn("Can't connect to LoginServer");
                    Thread.Sleep(1000);
                }
            }
        }
        public void LoginAccount(Account account)
        {
            if (!m_logginedAccounts.ContainsKey(account.Id))
            {
                m_logginedAccounts.Add(account.Id, account);
                Log.Info("[LoginServer] Account authed: " + account.Id + ":" + account.Name);
            }
            else
            {
                LogoutAccount(account.Id);
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="accountId"></param>
        /// <returns>Account or Null</returns>
        public Account GetLogginedAccount(int accountId) => m_logginedAccounts.ContainsKey(accountId) ? m_logginedAccounts[accountId] : null;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="accountId"></param>
        /// <returns></returns>
        public bool LogoutAccount(int accountId) => m_logginedAccounts.Remove(accountId);
        /// <summary>
        /// 
        /// </summary>
        /// <param name="account"></param>
        public void AuthenticationRequest(Account account)
        {
            int accountId = account.Id;
            if (m_loginConnection != null && m_loginConnection.Connected)
            {
                if (!m_loginRequests.ContainsKey(accountId))
                {
                    m_loginRequests.Add(accountId, account);
                    m_loginConnection.SendPacket(new SPL_AccountAuthentication(account.SessionKey));
                    return;
                }
            }
            else
            {
                account.Connection.Close();
                if (m_loginRequests.ContainsKey(accountId))
                    m_loginRequests.Remove(accountId);
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="account"></param>
        /// <param name="success"></param>
        public void AuthenticationResponse(ref Account account, bool success)
        {
            if (m_loginRequests.ContainsKey(account.Id))
            {
                Connection connection = m_loginRequests[account.Id].Connection;
                if (connection != null)
                {
                    connection.Account = account;

                    if (success)
                        LoginAccount(account);

                    connection.SendPacket(new SP_Login(success), !success);
                }
                m_loginRequests.Remove(account.Id);
            }
        }
        public void ReconnectAccount(Account account)
        {
            account.SessionKey.KeyReconnect = Utility.Random.Next();

            m_loginConnection.SendPacket(new SPL_AccountReconnectKey(account.Id, account.SessionKey.KeyReconnect));

            account.Connection.AionConnection().IsReconnected = true;
            account.Connection.SendPacket(new SP_ReconnectKey(), true);

            LogoutAccount(account.Id);
        }

        public void Initialize()
        {
            Start();
        }
    }
    public class WorldListener : TcpListener
    {
        public WorldListener() : base(IPAddress.Parse("0.0.0.0"), 7777)
        {

        }
    }
}
