using Common.Network.Packets.Aion;
using GameWorldServer.Model.Abyss;
using System.Collections.Generic;
using System.Linq;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_AbyssShieldInfos : ServerPacket
    {
        #region Variables
        protected IEnumerable<AbyssInfo> m_abyssInfos;
        #endregion
        public SP_AbyssShieldInfos(IEnumerable<AbyssInfo> abyssInfos)
        {
            m_abyssInfos = abyssInfos;
        }
        public SP_AbyssShieldInfos(params AbyssInfo[] abyssInfos)
        {
            m_abyssInfos = abyssInfos;
        }
        public override void WritePacket()
        {
            WriteShort(m_abyssInfos.Count());
            foreach (var artifact in m_abyssInfos)
            {
                WriteInt(artifact.AbyssId);
                WriteBool(artifact.Shield);
            }
        }
    }
}
