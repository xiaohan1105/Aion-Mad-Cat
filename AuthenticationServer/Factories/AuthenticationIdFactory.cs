using Common.IdFactory;

namespace AuthenticationServer.Factories
{
    public class AuthenticationIdFactory : IdFactory<AuthenticationIdStorageType, AuthenticationIdFactory>
    {
        public AuthenticationIdFactory() : base()
        {
            m_storages.Add(AuthenticationIdStorageType.Accounts, new IdStorage(1, int.MaxValue, AuthenticationIdStorageType.Accounts.ToString()));
        }
    }
    public enum AuthenticationIdStorageType
    {
        Accounts
    }
}
