using Common.Models.Colors;
using MathCore;
using System;

namespace Common.Network.Packets.Aion
{
    public abstract class ServerPacket : Packet
    {
        public ServerPacket() : base(PacketType.Server) { }

        public void WriteBytes(byte[] bytes)
        {
            Write(bytes, 0, bytes.Length);
        }
        public void WriteInt(int value)
        {
            WriteBytes(BitConverter.GetBytes(value));
        }
        public void WriteUInt(uint value)
        {
            WriteBytes(BitConverter.GetBytes(value));
        }
        public void WriteShort(short value)
        {
            WriteBytes(BitConverter.GetBytes(value));
        }
        public void WriteShort(int value)
        {
            WriteBytes(BitConverter.GetBytes((short)value));
        }
        public void WriteUShort(ushort value)
        {
            WriteBytes(BitConverter.GetBytes(value));
        }
        public void WriteLong(long value)
        {
            WriteBytes(BitConverter.GetBytes(value));
        }
        public void WriteFloat(float value)
        {
            WriteBytes(BitConverter.GetBytes(value));
        }
        public void WriteBool(bool value)
        {
            WriteByte(value ? (byte)1 : (byte)0);
        }
        public void WriteString(string str)
        {
            foreach (char c in str)
            {
                byte[] tmp = BitConverter.GetBytes(c);
                WriteBytes(tmp);
            }
            WriteShort(0);
        }
        public void WriteString(string str, int size)
        {
            if(str == null)
            {
                WriteBytes(new byte[size]);
            }
            else
            {
                foreach (char c in str)
                {
                    byte[] tmp = BitConverter.GetBytes(c);
                    WriteBytes(tmp);
                }
                if (size > (str.Length * 2))
                {
                    WriteBytes(new byte[size - (str.Length * 2)]);
                }
            }
        }
        public void WritePosition(Vector3F pos)
        {
            WriteFloat(pos.X);
            WriteFloat(pos.Y);
            WriteFloat(pos.Z);
        }
        public void WriteColor(ColorRGB color)
        {
            WriteByte(color.R);
            WriteByte(color.G);
            WriteByte(color.B);
        }
        public void WriteColor(ColorRGBA color)
        {
            WriteByte(color.R);
            WriteByte(color.G);
            WriteByte(color.B);
            WriteByte(color.A);
        }
        public void WriteAionDescription(int message)
        {
            WriteShort(0x24);
            WriteInt(message);
            WriteShort(0);
        }
        public void Skip(int byteCount)
        {
            WriteBytes(new byte[byteCount]);
        }
        public abstract void WritePacket();
    }
}
