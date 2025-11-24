using Common.Models.Colors;
using MathCore;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace Common.Network.Packets.Aion
{
    public abstract class ClientPacket : Packet
    {
        public ClientPacket() : base(PacketType.Client) { }

        public virtual void ReadProcessPacket() { }

        public abstract void RunProcessPacket();

        protected byte[] ReadBytes(int length)
        {
            byte[] result = new byte[length];
            Read(result, 0, length);
            return result;
        }

        protected new byte ReadByte()
        {
            return ReadBytes(1)[0];
        }

        protected bool ReadBool()
        {
            return ReadBytes(1)[0] == (byte)1;
        }

        protected int ReadInt()
        {
            return BitConverter.ToInt32(ReadBytes(4), 0);
        }

        protected long ReadLong()
        {
            return BitConverter.ToInt64(ReadBytes(8), 0);
        }

        protected uint ReadUInt()
        {
            return BitConverter.ToUInt32(ReadBytes(4), 0);
        }

        protected float ReadFloat()
        {
            return BitConverter.ToSingle(ReadBytes(4), 0);
        }

        protected short ReadShort()
        {
            return BitConverter.ToInt16(ReadBytes(2), 0);
        }

        protected ushort ReadUShort()
        {
            return BitConverter.ToUInt16(ReadBytes(2), 0);
        }
        protected Vector3F ReadCoordinates()
        {
            return new Vector3F(ReadFloat(), ReadFloat(), ReadFloat());
        }
        protected ColorRGB ReadColor() => (ColorRGB)ReadInt();
        protected string ReadString()
        {
            string result = "";
            char ch;
            while ((ch = BitConverter.ToChar(ReadBytes(2), 0)) != 0)
            {
                result += ch;
            }
            return result;
        }
        protected string ReadString(int size)
        {
            string result = ReadString();
            if (result != null)
            {
                ReadBytes(size - (result.Length * 2 + 2));
            }
            else
            {
                ReadBytes(size);
            }
            return result;
        }
        protected string ReadString16()
        {
            string result = "";
            char ch;
            while ((ch = BitConverter.ToChar(ReadBytes(4), 0)) != 0)
            {
                result += ch;
            }
            return result;
        }
    }
}
