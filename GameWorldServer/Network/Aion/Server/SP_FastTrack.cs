using Common.Network.Packets.Aion;
using GameWorldServer.Config.Model;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using System.Configuration;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_FastTrack : ServerPacket
    {
        bool _isFirst;
        int _currentServer, _newServerId;

        public SP_FastTrack(bool isFirst, int currentServer, int newServerId)
        {
            this._isFirst = isFirst;
            this._currentServer = currentServer;
            this._newServerId = newServerId;
        }

        public override void WritePacket()
        {
            PlayerObject player = ((AionClientConnection)Connection).Player;
            WriteInt(_newServerId);
            WriteInt(_currentServer);
            WriteUInt(player.ObjectId);
            WriteInt(_isFirst ? GameConfig.Instance.ServerId : _newServerId);
            WriteLong(0);
        }
    }
}
