using Common.Startup;
using Common.Startup.Attributes;
using Common.Startup.Enums;
using Common.Utilities.Patterns;
using GameWorldServer.Model.Abyss.Artifact;
using GameWorldServer.Model.Abyss.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.World.Services;
using GameWorldServer.Network.Aion.Server;
using System.Collections.Generic;
using System.Linq;

namespace GameWorldServer.Model.Abyss.Services
{
    [Startup(StartupType.Tenth)]
    public sealed class AbyssService : Singleton<AbyssService>, IStartup
    {
        #region Variables
        Dictionary<int, AbyssInfo> m_abyssInfos;
        Dictionary<int, ArtifactInfo> m_artifactInfos;
        #endregion
        #region Properties
        /// <summary>
        /// With artifact
        /// </summary>
        public IEnumerable<AbyssInfo> AbyssInfos => m_abyssInfos.Values.Concat(m_artifactInfos.Values.Cast<AbyssInfo>());
        public IEnumerable<ArtifactInfo> ArtifactInfos => m_artifactInfos.Values;
        #endregion
        public AbyssService()
        {
            m_abyssInfos = new Dictionary<int, AbyssInfo>();
            m_artifactInfos = new Dictionary<int, ArtifactInfo>();
        }
        public void Initialize()
        {
            //TODO
        }
        public void AddAbyss(AbyssInfo abyssInfo)
        {
            if (abyssInfo is ArtifactInfo)
                m_artifactInfos.Add(abyssInfo.AbyssId, abyssInfo as ArtifactInfo);
            else
                m_abyssInfos.Add(abyssInfo.AbyssId, abyssInfo);

            InfluenceService.Instance.UpdateInfluence();//TODO
            WorldService.Instance.DoAllPlayer(p => p.SendPacket(InfluenceService.Instance.InfluencePacket));
        }
        public AbyssInfo GetAbyssInfo(int abyssId)
        {
            if (m_abyssInfos.ContainsKey(abyssId))
                return m_abyssInfos[abyssId];
            if (m_artifactInfos.ContainsKey(abyssId))
                return m_artifactInfos[abyssId];
            return null;
        }

        public void OnEnterLevel(PlayerObject player)
        {
            var levelAbyssInfos = m_abyssInfos.Where(a => a.Value.Template.WorldId == player.WorldPosition.WorldId).Select(a => a.Value);
            var levelArtifacts = ArtifactInfos.Where(a => a.Template.WorldId == player.WorldPosition.WorldId);

            if (levelAbyssInfos.Count() > 0)
                player.SendPacket(new SP_AbyssShieldInfos(levelAbyssInfos));
            if (levelArtifacts.Count() > 0)
                player.SendPacket(new SP_AbyssArtifactInfos(levelArtifacts));
        }
    }
}
