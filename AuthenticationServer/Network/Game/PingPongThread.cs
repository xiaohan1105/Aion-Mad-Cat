using AuthenticationServer.Network.Game.Server;
using Common.Network;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AuthenticationServer.Network.Game
{
    class PingPongThread
    {
        Connection _connection;
        SPG_Ping _ping;
        bool _uptime;
        byte _requests = 0;

        public PingPongThread(Connection connection)
        {
            _connection = connection;
            _ping = new SPG_Ping();
            _uptime = true;
        }
        public void StartPing()
        {
            _ping = new SPG_Ping();
            _uptime = true;
            Task.Run(() =>
            {
                while (_uptime)
                {
                    if (!_uptime || ValidateResponse())
                    {
                        _connection.Close();
                        return;
                    }

                    _connection.SendPacket(_ping);
                    _requests++;
                    Thread.Sleep(5000);
                }
            });
        }
        bool ValidateResponse()
        {
            if (_requests >= 2)
            {
                _uptime = false;
                return true;
            }
            else
            {
                return false;
            }
        }
        public void onResponse()
        {
            _requests--;
        }
        public void StopPing()
        {
            _uptime = false;
        }
    }
}
