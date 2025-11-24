using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Friends.Enums;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;

namespace GameWorldServer.Model.Friends.Containers
{
    public class PlayerFriends
    {
        #region Variables
        protected PlayerObject m_player;
        protected ConcurrentDictionary<uint, PlayerFriend> m_friends;
        protected FriendStatus m_status = FriendStatus.Offline;
        #endregion
        #region Properties
        public FriendStatus Status => m_status;
        public ICollection<PlayerFriend> Friends => m_friends.Values;
        #endregion
        public PlayerFriends(PlayerObject player)
        {
            m_player = player;
            m_friends = new ConcurrentDictionary<uint, PlayerFriend>();
        }
        public PlayerFriends(PlayerObject player, IEnumerable<PlayerFriend> friends)
        {
            m_player = player;
            m_friends = new ConcurrentDictionary<uint, PlayerFriend>(friends.ToDictionary(f => f.FriendId));
        }
        public PlayerFriend this[uint friendId] => m_friends.ContainsKey(friendId) ? m_friends[friendId] : null;
        public PlayerFriend this[string friendName] => m_friends.FirstOrDefault(f => f.Value.Name.Equals(friendName, System.StringComparison.OrdinalIgnoreCase)).Value ?? null;
        public int Count => m_friends.Count;
        public bool IsFull => Count >= 100;
        public bool Contains(uint playerId) => m_friends.ContainsKey(playerId);
        public void AddFriend(PlayerFriend friend)
        {
            if (!m_friends.ContainsKey(friend.FriendId))
            {
                m_friends.TryAdd(friend.FriendId, friend);
            }
        }
        public PlayerFriend RemoveFriend(uint friendId)
        {
            m_friends.TryRemove(friendId, out var friend);
            return friend;
        }

        public PlayerFriend RemoveFriend(string friendName)
        {
            var friend = m_friends.FirstOrDefault(f => f.Value.Name.Equals(friendName, System.StringComparison.OrdinalIgnoreCase));

            m_friends.TryRemove(friend.Key, out var removedFriend);
            
            return removedFriend;
        }
        public void ChangeStatus(FriendStatus status)
        {
            var prevStatus = m_status;
            m_status = status;
            DoAll(f => f.Player.PlayerController.OnChangeFriendStatus(prevStatus, m_status, m_player.ObjectId));
            m_player.PlayerController.OnFriendStatus(status);
        }

        public void DoAll(Action<PlayerFriend> action)
        {
            foreach (var friend in m_friends)
            {
                if (friend.Value.Online)
                {
                    action?.Invoke(friend.Value);
                }
            }
        }
    }
}
