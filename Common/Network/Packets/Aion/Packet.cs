using System.IO;

namespace Common.Network.Packets.Aion
{
    public enum PacketType
    {
        Client, Server
    }
    public abstract class Packet : MemoryStream
    {
        public PacketType Type;
        public Connection Connection;
        public bool Crypted = true;
        public int Opcode;

        public Packet(PacketType direction)
        {
            Type = direction;
        }

    }
}
