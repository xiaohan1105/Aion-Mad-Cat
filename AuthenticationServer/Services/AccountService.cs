using AuthenticationServer.Database;
using AuthenticationServer.Network.Aion;
using AuthenticationServer.Network.Game;
using AuthenticationServer.Network.Game.Server;
using Common.Models;
using Common.Network;
using Common.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AuthenticationServer.Services
{
    public sealed class AccountService
    {
        private static AccountService instance = null;
        private static readonly object padlock = new object();
        public static AccountService Instance
        {
            get
            {
                lock (padlock)
                {
                    if (instance == null)
                    {
                        instance = new AccountService();
                    }
                    return instance;
                }
            }
        }
        public bool AddAccount(Account account)
        {
            return AuthenticationDbCollection.Instance.Accounts.SaveObject(account.DBAccount);
        }
        public Account GetAccount(string accountName)
        {
            return AuthenticationDbCollection.Instance.Accounts.Find(a => a.Name, accountName)?.CastObject<Account>() ?? null;
        }
    }
}
