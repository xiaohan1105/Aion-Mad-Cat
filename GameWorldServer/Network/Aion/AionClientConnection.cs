using Common.Network;
using Common.Network.Packets;
using Common.Network.Packets.Aion;
using Common.Utilities;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Templates;
using GameWorldServer.Network.Aion.Server;
using GameWorldServer.Network.Aion.Services;
using GameWorldServer.Network.Login.Server;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Sockets;

namespace GameWorldServer.Network.Aion
{
    public static class ConnectionFunction
    {
        public static AionClientConnection AionConnection(this Connection connection) => (AionClientConnection)connection;
    }
    public class AionClientConnection : Connection
    {
        public string MacAddress;
        public string HddSerial;
        public string LocalIp;

        public bool IsReconnected = false;

        public List<PlayerTemplate> PlayerCharacters;

        private PlayerObject m_player;
        public PlayerObject Player
        { 
            get => m_player; 
            set 
            {
                if (value == null)
                {
                    m_player.SetConnection(null);
                    m_player = value;
                }
                else
                {
                    m_player = value;
                    m_player.SetConnection(this);
                }
            } 
        }

        public AionClientConnection(TcpClient client) : base(client, new GameWorldCrypter(), true)
        {
            PlayerCharacters = new List<PlayerTemplate>();
        }

        public override bool BeginReadRaw(byte[] rawData, int size)
        {
            if (!Crypter?.Decrypt(ref rawData, 2, size - 2) ?? false)
            {
                Log.Warn("Decrypts failed!");
                return false;
            }

            // Process packet.
            MemoryStream stream = new MemoryStream(rawData, 2, rawData.Length - 2, false);

            short opcode = BitConverter.ToInt16(new byte[] { (byte)stream.ReadByte(), (byte)stream.ReadByte() }, 0);
            Type packetType = Packets.Instance.GetClientPacketType(opcode);

            stream.Position += 3;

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
            return true;
        }
        public override int BeginWriteRaw(ref ServerPacket packet)
        {
            packet.WriteShort(0); // Future length

            int cryptedOpcode = packet.Opcode + 0xD5 ^ 0xD5;
            packet.WriteShort((short)cryptedOpcode); // Crypted World Opcode
            packet.WriteByte(Crypt.staticServerPacketCode);
            packet.WriteShort((short)~cryptedOpcode);
            packet.WritePacket(); // Write contents of packet

            packet.Position = 0;
            packet.WriteShort((short)packet.Length);

            int length = (int)packet.Length;
            byte[] result = new byte[length];
            Array.Copy(packet.ToArray(), 0, result, 0, length);
            if (Crypter != null && packet.Crypted)
            {
                Crypter.Encrypt(ref result, 2, length - 2);
            }
            packet.Write(result, 2, length - 2);
            return length;
        }
        public override void OnConnect()
        {
            base.OnConnect();
            Log.Debug("New connection from " + GetRemoteIP());
            BeginWrite(new SP_CryptKey());
        }
        public override void OnDisconnect()
        {
            base.OnDisconnect();
            Log.Debug("Close connection from " + GetRemoteIP());
            if (NetworkService.Instance.LoginConnection != null && Account != null && !IsReconnected)
            {
                NetworkService.Instance.LoginConnection.SendPacket(new SPL_AccountDisconnect(Account.Id));
            }
            if (Player != null)
            {
                //CharacterService.OnDisconnect(Player);
                //Player.Dispose();
            }
        }
    }
}
