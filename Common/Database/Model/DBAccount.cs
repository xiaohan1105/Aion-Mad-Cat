using Common.Database.Attributes;

namespace Common.Database.Model
{
    [DbTable("accounts")]
    public class DBAccount : DbData
    {
        #region Variables
        int m_id;
        string m_name;
        string m_password;
        byte m_accessLevel;
        long m_lunaPoint;
        byte m_defaultServerId;
        #endregion

        [DbPrimaryKey]
        [DbIdLock(0)]
        [DbColumn("id")]
        public int Id { get => m_id; set { m_id = value; OnPropertyChanged(); } }
        [DbColumn("name")]
        public string Name { get => m_name; set { m_name = value; OnPropertyChanged(); } }
        [DbColumn("password")]
        public string Password { get => m_password; set { m_password = value; OnPropertyChanged(); } }
        [DbColumn("access_level")]
        public byte AccessLevel { get => m_accessLevel; set { m_accessLevel = value; OnPropertyChanged(); } }
        [DbColumn("luna_point")]
        [DbDefaultValue(0)]
        public long LunaPoint { get => m_lunaPoint; set { m_lunaPoint = value; OnPropertyChanged(); } }
        [DbColumn("default_server_id")]
        public byte DefaultServerId { get => m_defaultServerId; set { m_defaultServerId = value; OnPropertyChanged(); } }

        public DBAccount() : base()
        {
        }

        public DBAccount(int id, string name, string password, byte accessLevel, long lunaPoint, byte defaultServerId) : base()
        {
            m_id = id;
            m_name = name;
            m_password = password;
            m_accessLevel = accessLevel;
            m_lunaPoint = lunaPoint;
            m_defaultServerId = defaultServerId;
        }
    }
}
