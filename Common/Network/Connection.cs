using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Net;
using System.IO;
using Common.Models;
using Common.Utilities;
using Common.Network.Packets.Aion;

namespace Common.Network
{
    public abstract class Connection
    {
        #region Variables
        protected TcpClient m_client;
        protected IPAddress m_iPAddress;
        protected Crypter m_crypter;
        protected byte[] m_receiveBuffer;
        protected Queue<ServerPacket> m_packetSendQueue;
        protected bool m_readInterestEnabled;
        protected bool m_writeInterestEnabled;
        protected bool m_ready;
        protected MemoryStream m_receiveStream;

        protected Account m_account;
        #endregion
        #region Properties
        public IPAddress IPAddress => m_iPAddress;
        public Crypter Crypter => m_crypter;
        public bool Connected => m_client.Connected;
        public Account Account
        {
            get => m_account;
            set
            {
                m_account = value;
                if (value != null)
                    m_account.Connection = this;
            }
        }
        #endregion

        public Connection(TcpClient c, Crypter crypter, bool ready = false)
        {
            m_client = c;
            m_receiveBuffer = new byte[8192];
            m_receiveStream = new MemoryStream(8192 * 4);
            m_packetSendQueue = new Queue<ServerPacket>();
            m_readInterestEnabled = false;
            m_writeInterestEnabled = false;
            m_crypter = crypter;
            m_ready = ready;
        }

        public void SetClient(TcpClient client)
        {
            m_client = client;
        }

        public string GetRemoteIP()
        {
            return IPAddress?.ToString() ?? "NULL IP";
        }

        public void Close()
        {
            OnDisconnect();
            m_client?.Close();
        }

        public virtual void OnConnect()
        {
            m_iPAddress = ((IPEndPoint)m_client.Client.RemoteEndPoint).Address;
            BeginRead();
        }

        void BeginRead()
        {
            if (m_client?.Connected ?? false)
            {
                try
                {
                    m_client.Client.BeginReceive(m_receiveBuffer, 0, 8192, SocketFlags.None, new AsyncCallback(EndRead), m_receiveBuffer);
                }
                catch (Exception)
                {
                    Close();
                }
            }
        }

        public virtual void OnDisconnect()
        {

        }

        void EnableReadInterest()
        {
            if (m_readInterestEnabled)
                return;
            lock (m_receiveStream)
            {
                m_readInterestEnabled = true;

                // Read First Packet Size then go back at initial position.
                ushort size = BitConverter.ToUInt16(new byte[] { (byte)m_receiveStream.ReadByte(), (byte)m_receiveStream.ReadByte() }, 0);
                m_receiveStream.Position -= 2;

                while (size > 0 && size <= (m_receiveStream.Length - m_receiveStream.Position))
                {
                    //Log.Debug("Read: " + size + "-byte packet.");

                    // Read Packet Data including length
                    byte[] data = new byte[size];
                    m_receiveStream.Read(data, 0, size);

                    if (BeginReadRaw(data, size))
                    {
                        if (m_receiveStream.Length - m_receiveStream.Position > 2)
                        {
                            size = BitConverter.ToUInt16(new byte[] { (byte)m_receiveStream.ReadByte(), (byte)m_receiveStream.ReadByte() }, 0);
                            m_receiveStream.Position -= 2;
                        }
                        else
                            size = 0;
                    }
                }

                int remaining = (int)(m_receiveStream.Length - m_receiveStream.Position);
                if (remaining > 0)
                {
                    Log.Debug("Remaining Bytes : " + remaining);
                    // Read Latest Bytes
                    byte[] remdata = new byte[remaining];
                    m_receiveStream.Read(remdata, 0, remaining);
                    m_receiveStream.Position = 0;
                    m_receiveStream.Write(remdata, 0, remdata.Length);
                }
                else
                    m_receiveStream.Position = 0;

                m_readInterestEnabled = false;
            }
        }

        void EndRead(IAsyncResult result)
        {
            lock (m_receiveBuffer)
            {
                try
                {
                    int received = 0;

                    try
                    {
                        if(m_client.Client != null)
                        {
                            received = m_client.Client.EndReceive(result);
                        }
                        else
                        {
                            received = 0;
                        }
                    }
                    catch (Exception)
                    {
                        OnDisconnect();
                        return;
                    }

                    if (received <= 0)
                    {
                        OnDisconnect();
                        return;
                    }

                    //if (!Ready)
                    //{
                    //    Log.Warn("Received a " + received + "-byte packet while connection not ready to accept packets.");
                    //    return;
                    //}

                    // This is the full set of data.
                    // May contain several packets.
                    byte[] data = (byte[])result.AsyncState;

                    lock (m_receiveStream)
                    {
                        m_receiveStream.Write(data, 0, received);
                    }

                    if (!m_readInterestEnabled)
                    {
                        m_receiveStream.SetLength(m_receiveStream.Position);
                        m_receiveStream.Position = 0;
                        EnableReadInterest();
                    }
                }
                catch (Exception e)
                {
                    Log.Error("Error while processing client data!", e);
                }

                BeginRead();
            }
        }

        public abstract bool BeginReadRaw(byte[] rawData, int size);

        public void SendPacket(ServerPacket packet)
        {
            lock (m_packetSendQueue)
            {
                m_packetSendQueue.Enqueue(packet);
                if (!m_writeInterestEnabled)
                    EnableWriteInterest();
            }
        }

        public void SendPacket(ServerPacket packet, bool closeAfterPacket)
        {
            SendPacket(packet);
            if (closeAfterPacket)
                SendPacket(null);
        }

        void EnableWriteInterest()
        {
            m_writeInterestEnabled = true;
            while (m_packetSendQueue.Count > 0)
            {
                ServerPacket pkt = m_packetSendQueue.Dequeue();
                if (pkt == null)
                {
                    Close();
                    return;
                }
                BeginWrite(pkt);
            }
            m_writeInterestEnabled = false;
        }

        public abstract int BeginWriteRaw(ref ServerPacket packet);

        protected void BeginWrite(ServerPacket packet)
        {
            if (packet == null)
                return;
            int length = 0;
            try
            {
                // Here, packet is ready to be sent
                packet.Connection = this;
                packet.Position = 0;

                if (!Packets.Packets.Instance.HasServerOpcode(packet.GetType()))
                {
                    Log.Warn("No opcode defined for " + packet.GetType().Name);
                    return;
                }

                packet.Opcode = Packets.Packets.Instance.GetServerPacketOpcode(packet.GetType());

                length = BeginWriteRaw(ref packet);
            }
            catch (Exception e)
            {
                Log.Error("Error while writing to data sink!", e);
            }
            try
            {
                if (length > 0 && m_client.Client != null)
                {
                    // Send in socket
                    m_client.Client.BeginSend(packet.ToArray(), 0, length, SocketFlags.None, new AsyncCallback(EndWrite), packet);
                    if (!m_ready)
                        m_ready = true;
                }
            }
            catch (Exception)
            {
                Close();
            }
        }

        void EndWrite(IAsyncResult result)
        {
            if (m_client != null && m_client.Client != null && m_client.Client.Connected)
            {
                ServerPacket pkt = (ServerPacket)result.AsyncState;
                //Log.Debug("SP_Send " + GetRemoteIP() + ": " + pkt.GetType().Name + " (" + pkt.Length + ")");
            }
        }
    }
}
