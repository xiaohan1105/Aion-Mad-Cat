using Common.Network.Packets.Aion;
using GameWorldServer.Model.CP;
using GameWorldServer.Model.CP.Services;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_UseCp : ClientPacket
    {
        #region Variables
        protected bool m_reset;
        protected UseCp[] m_useCps;
        #endregion
        public override void ReadProcessPacket()
        {
            m_reset = ReadBool();
            if (m_reset)
            {
                ReadShort();//size (why?)
            }
            else
            {
                var size = ReadShort();
                m_useCps = new UseCp[size];
                for (int i = 0; i < size; i++)
                {
                    m_useCps[i] = new UseCp(ReadInt(), ReadShort());
                }
            }
        }

        public override void RunProcessPacket()
        {
            if (m_reset)
                CPService.ResetCps(Connection.AionConnection().Player);
            else
                CPService.UseCps(Connection.AionConnection().Player, m_useCps);
        }
    }
}
