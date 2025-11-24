using AuthenticationServer.Database;
using AuthenticationServer.Models;
using AuthenticationServer.Network.Aion;
using AuthenticationServer.Network.Aion.Server;
using AuthenticationServer.Services;
using Common.Models;
using Common.Network.Packets.Aion;
using Common.Utilities;
using OpenSSL.Crypto;
using System;
using System.Text;

namespace AuthenticationServer.Network.Aion.Client
{
    public class CP_Login : ClientPacket
    {
        byte[] _data;
        public override void ReadProcessPacket()
        {
            ReadInt();
            _data = new byte[128];
            Read(_data, 0, 128);
        }
        public override void RunProcessPacket()
        {

            byte[] decrypted = ((AuthenticationCrypter)Connection.Crypter).Rsa.PrivateDecrypt(_data, RSA.Padding.None);
            string AccountName = Encoding.UTF8.GetString(decrypted, 64, 32).Trim().Replace("\0", "");
            string AccountPassword = Encoding.UTF8.GetString(decrypted, 96, 32).Trim().Replace("\0", "");

            // if login ok
            Account account = AccountService.Instance.GetAccount("jacjozs");
            if (account != null /*&& account.Password == Utility.EncodePassword(AccountName, AccountPassword)*/)
            {
                Connection.Account = account;
                if (NetworkService.Instance.LoginAccount(account))
                {
                    account.SessionKey = new SessionKey(account.Id);
                    Connection.SendPacket(new SP_Login());
                }
                else
                {
                    Connection.SendPacket(new SP_LoginFailed(AuthenticationResponse.AlreadyConnected));
                }
            }
            else
            {
                Connection.SendPacket(new SP_LoginFailed(AuthenticationResponse.InvalidPassword));
            }
        }
    }
}
