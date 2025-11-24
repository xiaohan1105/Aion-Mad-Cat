using AuthenticationServer.Services;
using Common.Network;
using Common.Network.Packets;
using Common.Network.Packets.Aion;
using Common.Utilities;
using System;
using System.IO;
using System.Net;
using System.Net.Sockets;

namespace AuthenticationServer.Network.Game
{
    public class GameServerConnection : Connection
    {
        public byte ServerId { get; set; }
        PingPongThread m_pingPongThread;

        public GameServerConnection(TcpClient client) : base(client, null, true)
        {
            m_pingPongThread = new PingPongThread(this);
        }

        public override bool BeginReadRaw(byte[] rawData, int size)
        {
            // Process packet.
            MemoryStream stream = new MemoryStream(rawData, 2, rawData.Length - 2, false);
            int opcode = BitConverter.ToInt32(new byte[] { (byte)stream.ReadByte(), (byte)stream.ReadByte(), (byte)stream.ReadByte(), (byte)stream.ReadByte() }, 0);
            Type packetType = Packets.Instance.GetClientPacketType(opcode);
            if (packetType != null)
            {
                ClientPacket clientPacket = Activator.CreateInstance(packetType) as ClientPacket;
                try
                {
                    clientPacket.Write(stream.ToArray(), (int)stream.Position, (int)(stream.Length - stream.Position));
                    clientPacket.Position = 0;

                    Log.Debug("CP_Recv " + GetRemoteIP() + ": " + clientPacket.GetType().Name + " (" + clientPacket.Length + ")");
                    clientPacket.Connection = this;
                    clientPacket.Opcode = opcode;

                    clientPacket.ReadProcessPacket();
                    clientPacket.RunProcessPacket();
                }
                catch (Exception)
                {
                    return false;
                }
                finally
                {
                    stream.Close();
                    clientPacket.Close();
                }
            }
            else
            {
                Log.Warn("Unknown packet received from Game Server, opcode: " + string.Format("{0:X}", opcode) + " - size: " + (size - 2));
                return false;
            }
            return true;
        }

        public override int BeginWriteRaw(ref ServerPacket packet)
        {
            packet.WriteShort(0); // Future length
            packet.WriteInt(packet.Opcode);
            packet.WritePacket(); // Write contents of packet
            packet.Position = 0;
            packet.WriteShort((short)packet.Length);
            return (int)packet.Length;
        }

        public override void OnConnect()
        {
            base.OnConnect();
            Log.Debug("New game connection from " + GetRemoteIP());
        }

        public override void OnDisconnect()
        {
            base.OnDisconnect();
            StopPing();
            NetworkService.Instance.RemoveGameServer(ServerId);
            RealmService.Instance.SetServerStatus(ServerId, false);
            Log.Debug("Close game connection from " + GetRemoteIP());
        }

        public void StartPing()
        {
            m_pingPongThread.StartPing();
        }
        public void StopPing()
        {
            m_pingPongThread.StopPing();
        }
        public void onResponse()
        {
            m_pingPongThread.onResponse();
        }
    }
    public class GameWorldListener : TcpListener
    {
        public GameWorldListener(int port) : base(IPAddress.Parse("0.0.0.0"), port)
        {

        }
    }
}
