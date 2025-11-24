using Common.Database;
using Common.Database.Attributes;
using Common.Database.Enums;

namespace GameWorldServer.Database.Model
{
    [DbTable("friends")]
    public class DBFriend : DbData
    {
        uint m_playerId;
        uint m_friendId;
        string m_note;

        [DbPrimaryKey]
        [DbForeignKey(typeof(DBPlayer), "id", ForeignKeyType.OnDeleteCascade, ForeignKeyType.OnUpdateCascade)]
        [DbColumn("player_id")]
        public uint PlayerId { get => m_playerId; set { m_playerId = value; OnPropertyChanged(); } }
        [DbPrimaryKey]
        [DbForeignKey(typeof(DBPlayer), "id", ForeignKeyType.OnDeleteCascade, ForeignKeyType.OnUpdateCascade)]
        [DbColumn("friend_id")]
        public uint FriendId { get => m_friendId; set { m_friendId = value; OnPropertyChanged(); } }
        [DbColumn("note")]
        [DbDefaultValue("''")]
        public string Note { get => m_note; set { m_note = value; OnPropertyChanged(); } }
        public DBFriend() : base()
        {
        }

        public DBFriend(uint playerId, uint friendId) : base()
        {
            m_playerId = playerId;
            m_friendId = friendId;
            m_note = "";
        }
    }
}
