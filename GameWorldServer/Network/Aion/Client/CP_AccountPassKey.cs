using Common.Network.Packets.Aion;
using Common.Utilities;
using GameWorldServer.Model;
using GameWorldServer.Network.Aion.Server;
using System;
using System.Text;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_AccountPassKey : ClientPacket
    {
        byte _unk;
        string _passKey, _newPassKey;
        AccountPassKeyResponse _response;

        public override void ReadProcessPacket()
        {
            _response = (AccountPassKeyResponse)ReadByte();
            _unk = ReadByte();
            Console.WriteLine(ReadString16());
            if(_response == AccountPassKeyResponse.EditKey)
            {
                _newPassKey = Encoding.UTF8.GetString(ReadBytes(48));
            }
        }

        public override void RunProcessPacket()
        {
            Connection.SendPacket(new SP_AccountPasskey(_unk, 0, AccountPassKeyType.InputKeyDialog, AccountPassKeyResponse.InputKey));
        }
    }
}
