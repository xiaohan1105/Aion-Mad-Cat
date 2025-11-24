using GameWorldServer.Database.Model;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Templates;
using GameWorldServer.Model.Friends.Enums;
using System;

namespace GameWorldServer.Model.Friends
{
    public class PlayerFriend
    {
        #region Variables
        protected DBFriend m_dBFriend;
        protected PlayerTemplate m_template;
        protected PlayerObject m_player;
        #endregion
        #region Properties
        public DBFriend DBFriend => m_dBFriend;
        public PlayerTemplate Template { get => m_template; set => m_template = value; }
        public PlayerObject Player { get => m_player; set { m_player = value; m_template = m_player == null ? m_template : m_player.PlayerTemplate; } }
        public uint FriendId => m_dBFriend.FriendId;
        public string Name => m_template.Name;
        public int Level => m_template.Level;
        public PlayerClass Class => m_template.Class;
        public bool Online => m_player != null;
        public int WorldId => m_template.WorldId;
        public DateTime LastOnline => m_template.LastOnlineTime;
        public string Note => m_template.Note;
        public string FriendNote { get => m_dBFriend.Note; set => m_dBFriend.Note = value; }
        public FriendStatus Status => m_player?.Friends.Status ?? FriendStatus.Offline;
        #endregion
        public PlayerFriend(DBFriend dBFriend)
        {
            m_dBFriend = dBFriend;
        }
        public PlayerFriend(uint ownerId, PlayerObject friend)
        {
            m_dBFriend = new DBFriend(ownerId, friend.ObjectId);
            Player = friend;
        }
    }
}
