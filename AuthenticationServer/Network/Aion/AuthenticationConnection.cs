using AuthenticationServer.Network.Aion.Server;
using Common.Models;
using Common.Network;
using Common.Network.Packets;
using Common.Network.Packets.Aion;
using Common.Utilities;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace AuthenticationServer.Network.Aion
{
    public class AuthenticationConnection : Connection
    {
        public AuthenticationConnection(TcpClient client) : base(client, new AuthenticationCrypter()) { }

        public override void OnConnect()
        {
            base.OnConnect();
            this.m_ready = true;
            Log.Debug("New aion connection from " + GetRemoteIP());
            BeginWrite(new SP_Init());
        }

        public override void OnDisconnect()
        {
            base.OnDisconnect();
            Log.Debug("Close aion connection from " + GetRemoteIP());
        }

        public override bool BeginReadRaw(byte[] rawData, int size)
        {
            // Decrypt the chunk
            if (Crypter != null && !Crypter.Decrypt(ref rawData, 2, size - 2))
            {
                Log.Warn("Decrypts failed!");
                return false;
            }

            // Process packet.
            MemoryStream stream = new MemoryStream(rawData, 2, rawData.Length - 2, false);

            byte opcode = (byte)stream.ReadByte();
            Type packetType = Packets.Instance.GetClientPacketType(opcode);

            if (packetType != null)
            {
                ClientPacket clientPacket = Activator.CreateInstance(packetType) as ClientPacket;
                try
                {
                    clientPacket.Write(stream.ToArray(), (int)stream.Position, (int)(stream.Length - stream.Position));
                    clientPacket.Position = 0;
                    stream.Close();

                    Log.Debug("CP_Recv " + GetRemoteIP() + ": " + clientPacket.GetType().Name + " (" + clientPacket.Length + ")");
                    clientPacket.Connection = this;
                    clientPacket.Opcode = opcode;

                    clientPacket.ReadProcessPacket();
                    clientPacket.RunProcessPacket();

                    return true;
                }
                catch (Exception e)
                {
                    Log.Error("Cannot process client packet!", e);
                    return false;
                }
                finally
                {
                    clientPacket.Close();
                }
            }
            else
            {
                Log.Warn("Unknown packet received from AION client, opcode: " + string.Format("{0:X}", opcode) + " - size: " + (size - 2));
                return false;
            }
        }

        public override int BeginWriteRaw(ref ServerPacket packet)
        {
            packet.WriteShort(0); // Future length
            packet.WriteByte((byte)packet.Opcode);
            packet.WritePacket(); // Write contents of packet
            int length = (int)packet.Length;
            byte[] result = new byte[length * 4];
            Array.Copy(packet.ToArray(), 0, result, 0, length);
            if (Crypter != null && packet.Crypted)
            {
                length = Crypter.Encrypt(ref result, 2, length - 2) + 2;
            }
            packet.Position = 0;
            packet.WriteShort((short)length);
            packet.Write(result, 2, length - 2);
            return length;
        }
    }
    public class AuthenticationListener : TcpListener
    {
        public AuthenticationListener() : base(IPAddress.Parse("0.0.0.0"), 2666) { }
    }
}
