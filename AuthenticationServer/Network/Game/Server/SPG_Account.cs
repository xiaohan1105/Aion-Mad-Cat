using Common.Models;
using Common.Network.Packets.Aion;

namespace AuthenticationServer.Network.Game.Server
{
    public class SPG_Account : ServerPacket
    {
        Account _account;
        bool _success;

        public SPG_Account(Account account, bool success)
        {
            _account = account;
            _success = success;
        }

        public override void WritePacket()
        {
            WriteBool(_success);
            if (_success)
            {
                WriteInt(_account.Id);
                WriteString(_account.Name);
                WriteByte(_account.AccessLevel);
                WriteLong(_account.LunaPoint);
                WriteInt(_account.SessionKey.KeyLogin);
                WriteInt(_account.SessionKey.KeyWorld1); 
                WriteInt(_account.SessionKey.KeyWorld2);
            }
            else
            {
                WriteString(_account.Name);
            }
        }
    }
}
