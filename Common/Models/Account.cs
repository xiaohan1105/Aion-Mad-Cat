using Common.Database;
using Common.Database.Model;
using Common.Network;

namespace Common.Models
{
    public class Account
    {
        #region Variables
        protected DBAccount m_dBAccount;
        protected SessionKey m_sessionKey;
        protected Connection m_connection;
        #endregion
        #region Properies
        public DBAccount DBAccount => m_dBAccount;
        public int Id => m_dBAccount.Id;
        public string Name => m_dBAccount.Name;
        public string Password => m_dBAccount.Password;
        public byte AccessLevel => m_dBAccount.AccessLevel;
        public long LunaPoint { get => m_dBAccount.LunaPoint; set => m_dBAccount.LunaPoint = value; }
        public byte DefaultServerId { get => m_dBAccount.DefaultServerId; set => m_dBAccount.DefaultServerId = value; }
        public SessionKey SessionKey { get => m_sessionKey; set => m_sessionKey = value; }
        public Connection Connection { get => m_connection; set => m_connection = value; }
        #endregion
        public Account(DBAccount dBAccount) : base()
        {
            m_dBAccount = dBAccount;
        }
        public Account(int id, string name = null, byte accessLevel = 0, long lunaPoint = 0) : base()
        {
            m_dBAccount = new DBAccount(id, name, null, accessLevel, lunaPoint, 0);
        }
        public Account(int id, string name, string password, byte accessLevel, long lunaPoint = 0, byte defaultServerId = 0) : base()
        {
            m_dBAccount = new DBAccount(id, name, password, accessLevel, lunaPoint, defaultServerId);
        }
    }
}
