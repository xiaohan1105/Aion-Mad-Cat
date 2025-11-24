using Common.Network.Packets.Aion;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_Resurrect : ServerPacket
    {
        #region Variables
        protected string m_name;
        protected ushort m_skillId;
        #endregion
        public SP_Resurrect(string name, ushort skillId = 0)
        {
            m_name = name;
            m_skillId = skillId;
        }
        public override void WritePacket()
        {
            WriteString(m_name);
            WriteUShort(m_skillId);
            WriteInt(0);
        }
    }
}
