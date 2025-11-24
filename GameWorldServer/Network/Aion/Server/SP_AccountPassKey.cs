using Common.Network.Packets.Aion;
using GameWorldServer.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_AccountPasskey : ServerPacket
    {
        byte _unk;
        int _wrongCount;
        AccountPassKeyType _type;
        AccountPassKeyResponse _response;

        public SP_AccountPasskey(AccountPassKeyType type)
        {
            _type = type;
        }

        public SP_AccountPasskey(byte unk, int wrongCount, AccountPassKeyType type, AccountPassKeyResponse response)
        {
            _unk = unk;
            _wrongCount = wrongCount;
            _type = type;
            _response = response;
        }

        public override void WritePacket()
        {
            WriteByte((byte)_type);
            if(_type == AccountPassKeyType.MessageDialog)
            {
                WriteByte((byte)_response);
                WriteByte(_unk);
                WriteBool(_wrongCount > 0);
                WriteInt(_wrongCount);
                WriteInt(5);
            }
        }
    }
}
