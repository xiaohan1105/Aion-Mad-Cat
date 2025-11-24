using Common.Database;
using GameWorldServer.Database;
using GameWorldServer.Database.Model;
using GameWorldServer.Model.AionObject.Items;
using GameWorldServer.Model.AionObject.Items.Enums;
using GameWorldServer.Model.AionObject.Items.Factories;
using GameWorldServer.Model.AionObject.Items.Services;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Services;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Templates;
using GameWorldServer.Model.Mail.Containers;
using GameWorldServer.Model.Mail.Enums;
using GameWorldServer.Model.Mail.Factories;
using GameWorldServer.Model.World.Services;

namespace GameWorldServer.Model.Mail.Services
{
    public sealed class MailService
    {
        public static PlayerMails GetPlayerMail(uint playerId)
        {
            var mails = GameDbCollection.Instance.Mails.Query
                .Join<DBItem>(m => m.ItemObjectId).LeftJoin(i => i.ObjectId)
                .Where(m => m.RecipientId).Equal(playerId).Execute().GetObjects().CastObjects<PlayerMail>();

            return new PlayerMails(playerId, mails);
        }
        public static void SendMail(PlayerObject player, string recipientName, string title, string message, MailType type, long kinah, uint itemObjectId, long itemCount)
        {
            if (title.Length > 20)
                title = title.Substring(0, 20);

            if (message.Length > 1000)
                message = message.Substring(0, 1000);

            var recipient = WorldService.Instance.GetPlayer(recipientName);

            PlayerTemplate recipientTemplate = null;

            if (recipient == null)
                recipientTemplate = GameDbCollection.Instance.Players.Find(p => p.Name, recipientName)?.CastObject<PlayerTemplate>() ?? null;

            if (recipientTemplate == null)
            {
                player.PlayerController.DisplayMailSystemMessage(MailSystemMessage.NoSuchCharacterName);
                return;
            }
            if (player.Race != recipientTemplate.Race && !player.IsAdmin)
            {
                player.PlayerController.DisplayMailSystemMessage(MailSystemMessage.MailIsOneRaceOny);
                return;
            }
            var recipientMailCount = GameDbCollection.Instance.Mails.Query.Select(m => m.ObjectId).Where(m => m.RecipientId).Equal(recipientTemplate.Id).Execute().Count;
            if (recipientMailCount > 99)
            {
                player.PlayerController.DisplayMailSystemMessage(MailSystemMessage.RecipientMailboxFull);
                return;
            }
            var itemObject = player.Inventory.GetItem(itemObjectId);
            long price = PricesService.Instance.GetMailPrice(type, kinah, itemObject, itemCount);
            ItemObject mailItem = null;
            if (itemObjectId > 0 && itemCount > 0)
            {
                if (itemObject == null)
                    return;

                if (itemObject.Template.IsStackable && itemObject.Count > itemCount)
                {
                    ItemService.DecreasedItem(player, itemObject, itemCount);
                    mailItem = ItemFactory.CreateSingleItem(recipientTemplate.Id, itemObject.Template, itemCount, itemObject.CreatorName, StorageType.Mailbox);
                }
                else
                {
                    mailItem = ItemService.RemoveItem(player, itemObject.ObjectId, ItemRemoveType.Register);
                    mailItem.DBItem.PlayerId = recipientTemplate.Id;
                    mailItem.StorageType = StorageType.Mailbox;
                }
            }

            PlayerMail letter = MailFactory.CreateMail(recipientTemplate.Id, player.Name, title, message, type, mailItem, kinah);

            if (GameDbCollection.Instance.Items.SaveObject(mailItem.DBItem) && GameDbCollection.Instance.Mails.SaveObject(letter.DBMail))
            {
                if (recipient != null)
                {
                    recipient.Mails.AddMail(letter);
                }
                player.PlayerController.DisplayMailSystemMessage(MailSystemMessage.MailSendSuccess);
            }
        }
        public static void ReadMail(PlayerObject player, uint letterId)
        {
            PlayerMail letter = player.Mails.GetLetter(letterId);
            if (letter == null) return;

            player.PlayerController.OnReadMail(letter);

            letter.Readed = true;
        }
        public static void GetMailAttachment(PlayerObject player, uint letterId, MailAttachmentType type)
        {
            var letter = player.Mails[letterId];
            if (letter == null) return;

            switch (type)
            {
                case MailAttachmentType.All:
                    ItemService.AddKinah(player, letter.Kinah);
                    AbyssPlayerService.AddAbyssPoint(player, letter.AbyssPoint);
                    player.PlayerController.MoveItem(letter.ItemObjectId, letter.Item.StorageType, StorageType.Cube, player.Inventory.LookupFreeSlot);//TODO
                    player.PlayerController.OnGotAttachmentsFromMail(letterId);

                    letter.Kinah = 0;
                    letter.AbyssPoint = 0;
                    letter.Item = null;
                    break;
                case MailAttachmentType.OnlyKinah:
                    ItemService.AddKinah(player, letter.Kinah);
                    player.PlayerController.OnGotKinahFromMail(letterId);

                    letter.Kinah = 0;
                    break;
                case MailAttachmentType.OnlyAbyssPoint:
                    AbyssPlayerService.AddAbyssPoint(player, letter.AbyssPoint);
                    player.PlayerController.OnGotAbyssPointFromMail(letterId);

                    letter.AbyssPoint = 0;
                    break;
                default:
                    break;
            }
        }
        public static void DeleteMails(PlayerObject player, params uint[] mailsIds)
        {
            foreach (var letterId in mailsIds)
            {
                player.Mails.RemoveMail(letterId);
            }

            player.PlayerController.OnRemovedMails();
        }
        public static void ReadExpressMails(PlayerObject player, bool open)
        {
            if (open)
            {
                player.PlayerController.OpenExpressMailDialog();
            }
            else
            {
                player.PlayerController.CloseExpressMailDialog();
            }
        }
    }
}
