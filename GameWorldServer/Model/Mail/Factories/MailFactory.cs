using GameWorldServer.Factories;
using GameWorldServer.Model.AionObject.Items;
using GameWorldServer.Model.Mail.Enums;

namespace GameWorldServer.Model.Mail.Factories
{
    public class MailFactory
    {
        public static PlayerMail CreateMail(uint recipientId, string senderName, string title, string message, MailType type, ItemObject item = null, long kinah = 0, long abyssPoint = 0)
        {
            return new PlayerMail((uint)GameIdFactory.Instance.NextId(GameIdStorageType.Mails), recipientId, senderName, title, message, type, item, kinah, abyssPoint);
        }
    }
}
