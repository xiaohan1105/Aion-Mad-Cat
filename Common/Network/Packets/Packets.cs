using Common.Network.Packets.Aion;
using System;
using System.Collections.Generic;

namespace Common.Network.Packets
{
    public abstract class Packets
    {
        Dictionary<int, Type> m_clientPacketsOpcs = new Dictionary<int, Type>();
        Dictionary<Type, int> m_serverPacketsOpcs = new Dictionary<Type, int>();

        public static Packets Instance;
        public abstract void Initialize();

        public Type GetClientPacketType(int opcode)
        {
            Type result;
            m_clientPacketsOpcs.TryGetValue(opcode, out result);
            return result;
        }

        public bool HasServerOpcode(Type type)
        {
            return m_serverPacketsOpcs.ContainsKey(type);
        }

        public int GetServerPacketOpcode(Type type)
        {
            int result;
            m_serverPacketsOpcs.TryGetValue(type, out result);
            return result;
        }

        protected void AddClientPacket<T>(int op) where T : ClientPacket
        {
            m_clientPacketsOpcs.Add(op, typeof(T));
        }
        protected void AddServerPacket<T>(int op) where T : ServerPacket
        {
            m_serverPacketsOpcs.Add(typeof(T), op);
        }
    }
}
