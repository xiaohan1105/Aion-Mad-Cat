using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Common.Models
{
    public class SessionKey
    {
        public int AccountId { get; set; }
        public int KeyLogin { get; set; }
        public int KeyWorld1 { get; set; }
        public int KeyWorld2 { get; set; }
        public int KeyReconnect { get; set; }
        Random rnd = new Random();

        public SessionKey(int accountId)
        {
            AccountId = accountId;
            KeyLogin = rnd.Next();
            KeyWorld1 = rnd.Next();
            KeyWorld2 = rnd.Next();
            KeyReconnect = rnd.Next();
        }

        public bool CheckLogin(int accountId, int keyLogin)
        {
            return this.AccountId == accountId && this.KeyLogin == keyLogin;
        }
        public bool CheckReconnect(int accountId, int keyLogin, int keyReconnect)
        {
            return this.AccountId == accountId && this.KeyLogin == keyLogin && this.KeyReconnect == keyReconnect;
        }
        public bool CheckSessionKey(int accountId, int keyLogin, int keyWorld1, int keyWorld2)
        {
            return (KeyWorld1 == keyWorld1 && AccountId == accountId && KeyWorld2 == keyWorld2 && KeyLogin == keyLogin);
        }
    }
}
