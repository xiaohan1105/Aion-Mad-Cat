using Common.Models;
using Common.Network;
using Common.Network.Packets;
using Common.Network.Packets.Aion;
using Common.Utilities;
using GameWorldServer.Network.Aion.Services;
using GameWorldServer.Network.Login.Server;
using System;
using System.IO;
using System.Net.Sockets;

namespace GameWorldServer.Network.Login
{
    public delegate void AccountDelegate(Account account);
    public class LoginConnection : Connection
    {
        public LoginConnection(TcpClient client) : base(client, null)
        {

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
                    stream.Close();

                    //Log.Debug("CP_Recv " + GetRemoteIP() + ": " + clientPacket.GetType().Name + " (" + clientPacket.Length + ")");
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
                    clientPacket.Close();
                }
            }
            else
            {
                Log.Warn("Unknown packet received from Login Server, opcode: " + string.Format("{0:X}", opcode) + " - size: " + (size - 2));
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
            BeginWrite(new SPL_Init());
        }

        public override void OnDisconnect()
        {
            base.OnDisconnect();
            Log.Warn("Connection with AuthenticationServer lost...");
            NetworkService.Instance.ConnectingLogin();
        }
    }
}
