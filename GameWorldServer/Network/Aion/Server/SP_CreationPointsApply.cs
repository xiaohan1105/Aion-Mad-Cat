using Common.Network.Packets.Aion;
using GameWorldServer.Model.CP;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_CreationPointsApply : ServerPacket
    {
        #region Variables
        bool m_reset;
        UseCp[] m_useCps;
        #endregion
        public SP_CreationPointsApply(bool reset)
        {
            m_reset = reset;
            m_useCps = new UseCp[0];
        }
        public SP_CreationPointsApply(UseCp[] useCps)
        {
            m_useCps = useCps;
            m_reset = false;
        }
        public override void WritePacket()
        {
            WriteBool(true);
            WriteBool(m_reset);
            WriteShort(m_useCps.Length);
            foreach (var useCp in m_useCps)
            {
                WriteInt(useCp.Template.Id);
                WriteShort(useCp.Point);
            }
        }
    }
}
