using AuthenticationServer.Factories;
using Common.Database;
using Common.Database.Model;

namespace AuthenticationServer.Database
{
    public class AuthenticationDbCollection : DbCollection<AuthenticationIdStorageType, AuthenticationIdFactory, AuthenticationDbCollection>
    {
        #region Variables
        protected DbSet<DBAccount, AuthenticationIdStorageType, AuthenticationIdFactory> m_accounts;
        #endregion
        #region Properties
        public DbSet<DBAccount, AuthenticationIdStorageType, AuthenticationIdFactory> Accounts => m_accounts;
        #endregion
        public AuthenticationDbCollection()
        {
            m_accounts = new DbSet<DBAccount, AuthenticationIdStorageType, AuthenticationIdFactory>();
        }
    }
}
