using Common.Database;
using GameWorldServer.Database;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Services;
using GameWorldServer.Model.Friends.Containers;
using GameWorldServer.Model.Friends.Enums;
using GameWorldServer.Model.Friends.Requests;
using GameWorldServer.Model.World.Services;
using GameWorldServer.Network.Aion.Server;
using System;

namespace GameWorldServer.Model.Friends.Services
{
    public sealed class FriendService
    {
        public static PlayerFriends GetPlayerFriends(PlayerObject player)
        {
            var friends = GameDbCollection.Instance.Friends.FindAll(f => f.PlayerId, player.ObjectId).CastObjects<PlayerFriend>();
            return new PlayerFriends(player, friends);
        }
        public static void FriendRequest(PlayerObject player, string friendName)
        {
            if (player == null) return;
            if (player.Name.Equals(friendName, StringComparison.OrdinalIgnoreCase)) return;

            if (player.Friends.IsFull)
            {
                player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_BUDDYLIST_LIST_FULL);
                return;
            }

            if (!PlayerService.Instance.CheckNameExists(friendName))
            {
                player.PlayerController.DisplayFriendSystemMessage(friendName, FriendSystemMessage.NotFound);
                return;
            }
            var friend = WorldService.Instance.GetPlayer(friendName);
            if (friend == null)
            {
                player.PlayerController.DisplayFriendSystemMessage(friendName, FriendSystemMessage.IsOffline);
                return;
            }
            if (friend.Race != player.Race)
            {
                player.PlayerController.DisplayFriendSystemMessage(friendName, FriendSystemMessage.NotFound);
                return;
            }
            if (player.Friends.Contains(friend.ObjectId))
            {
                player.PlayerController.DisplayFriendSystemMessage(friendName, FriendSystemMessage.AlreadyFriend);
                return;
            }
            if (friend.Friends.IsFull)
            {
                friend.PlayerController.DisplayFriendSystemMessage(friendName, FriendSystemMessage.ListFull);
                return;
            }
            //TODO Block list
            var request = new AddFriendRequest(player);
            if (!player.PlayerController.Request(SP_QuestionDialog.STR_BUDDYLIST_ADD_BUDDY_REQUEST, request, 0, () => !friend.ClientSetting.Deny.HasFlag(DeniedStatus.Friend), player.Name))
            {
                if (friend.ClientSetting.Deny.HasFlag(DeniedStatus.Friend))
                {
                    player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_MSG_REJECTED_FRIEND(friend.Name));
                }
                else
                {
                    player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_BUDDYLIST_BUSY);
                }
            }
        }
        public static void MakeFriend(PlayerObject friend1, PlayerObject friend2)
        {
            friend1.Friends.AddFriend(new PlayerFriend(friend1.ObjectId, friend2));
            friend2.Friends.AddFriend(new PlayerFriend(friend2.ObjectId, friend1));

            friend1.PlayerController.OnFriendList();
            friend2.PlayerController.OnFriendList();

            friend1.PlayerController.DisplayFriendSystemMessage(friend2.Name, FriendSystemMessage.Added);
            friend2.PlayerController.DisplayFriendSystemMessage(friend1.Name, FriendSystemMessage.Added);
        }
        public static void DeleteFriend(PlayerObject player, string friendName)
        {
            var removedFriend = player.Friends.RemoveFriend(friendName);

            if (removedFriend == null)
            {
                player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_BUDDYLIST_NOT_IN_LIST);
                return;
            }

            GameDbCollection.Instance.Friends.RemoveObject(removedFriend.DBFriend);

            player.PlayerController.OnFriendList();
            player.PlayerController.DisplayFriendSystemMessage(removedFriend.Name, FriendSystemMessage.Removed);
            player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_BUDDYLIST_REMOVE_CHARACTER(removedFriend.Name));

            var friend = WorldService.Instance.GetPlayer(friendName);
            if (friend != null)
            {
                GameDbCollection.Instance.Friends.RemoveObject(friend.Friends.RemoveFriend(player.ObjectId).DBFriend);

                friend.PlayerController.OnFriendList();
                friend.PlayerController.OnFriendNotify(player.Name, FriendNotify.Deleted);
                friend.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_BUDDYLIST_REMOVE_CHARACTER(player.Name));
            }
            else
            {
                GameDbCollection.Instance.Friends.Query.Where(f => f.FriendId).Equal(player.ObjectId).And().Where(f => f.PlayerId).Equal(removedFriend.FriendId).Delete().Execute();
            }
        }

        public static void FriendNote(PlayerObject player, string name, string note)
        {
            var friend = player.Friends[name];
            if (friend == null)
            {
                player.PlayerController.DisplayFriendSystemMessage(name, FriendSystemMessage.NotFound);
                return;
            }
            friend.FriendNote = note;
            player.PlayerController.OnFriendList();
            player.PlayerController.DisplayFriendSystemMessage(name, FriendSystemMessage.Note);
        }
    }
}
