using GameWorldServer.Model.Abyss.Artifact.Enums;
using GameWorldServer.Model.Abyss.Artifact.Templates;
using GameWorldServer.Model.Abyss.Templates;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;

namespace GameWorldServer.Model.Abyss.Artifact
{
    public class ArtifactInfo : AbyssInfo
    {
        #region Variables
        protected ArtifactStatus m_status;
        protected ArtifactTemplate m_artiactTemplate;
        #endregion
        #region Properties
        public int ArtifactId => m_artiactTemplate.Id;
        public ArtifactStatus Status => m_status;
        #endregion
        public ArtifactInfo(ArtifactTemplate artifactTemplate, AbyssTemplate template, Race race = Race.Dragon) : base(template, race)
        {
            m_artiactTemplate = artifactTemplate;
            m_status = ArtifactStatus.Idle;
        }

        public bool Teleportable(PlayerObject player)
        {
            return false;
        }
    }
}
