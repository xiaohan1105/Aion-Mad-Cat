using Common.Network.Packets.Aion;
using GameWorldServer.Model.Abyss.Artifact;
using System.Collections.Generic;
using System.Linq;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_AbyssArtifactInfos : ServerPacket
    {
        #region Variables
        protected IEnumerable<ArtifactInfo> m_artifacts;
        #endregion
        public SP_AbyssArtifactInfos(params ArtifactInfo[] artifacts)
        {
            m_artifacts = artifacts;
        }
        public SP_AbyssArtifactInfos(IEnumerable<ArtifactInfo> artifacts)
        {
            m_artifacts = artifacts;
        }
        public override void WritePacket()
        {
            WriteShort(m_artifacts.Count());
            foreach (var artifact in m_artifacts)
            {
                WriteInt(artifact.ArtifactId);
                WriteByte((byte)artifact.Status);
                WriteInt(0);
                WriteBool(artifact.Teleportable(Connection.AionConnection().Player));
            }
        }
    }
}
